using System.Security.Claims;
using System.Text;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Domain.Enums;
using Kitsune.Domain.Modules.Assessment;
using Kitsune.Domain.Modules.Dictionary;
using Kitsune.Domain.Modules.Learning;
using Kitsune.Infrastructure.Security;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Kitsune.Tests;

public sealed class MigratedDomainAndSecurityTests
{
    [Theory]
    [InlineData(0, true, 1, 1, 30)]
    [InlineData(1, true, 2, 1, 480)]
    [InlineData(2, true, 3, 2, 2880)]
    [InlineData(6, true, 7, 60, 86400)]
    [InlineData(7, true, 7, 60, 86400)]
    [InlineData(1, false, 1, 1, 30)]
    [InlineData(3, false, 2, 1, 480)]
    [InlineData(5, false, 4, 5, 7200)]
    [InlineData(6, false, 4, 5, 7200)]
    [InlineData(7, false, 5, 10, 14400)]
    public void SrsScheduler_CalculatesExpectedEightBoxTransitions(
        int currentBox,
        bool isCorrect,
        int expectedNextBox,
        int expectedIntervalDays,
        int expectedDelayMinutes)
    {
        var now = new DateTime(2026, 12, 19, 10, 0, 0, DateTimeKind.Utc);

        var transition = SrsScheduler.CalculateQuizReviewTransition(
            currentBox,
            SrsScheduler.DefaultEaseFactor,
            currentRepetitions: 2,
            isCorrect,
            now);

        Assert.Equal(expectedNextBox, transition.NextBoxLevel);
        Assert.Equal(expectedIntervalDays, transition.IntervalDays);
        Assert.Equal(now.AddMinutes(expectedDelayMinutes), transition.NextReviewUtc);
        Assert.Equal(isCorrect ? SrsRating.Good : SrsRating.Again, transition.Rating);
    }

    [Fact]
    public void SrsScheduler_FlashcardCompletionPromotesNewCardToBoxOne()
    {
        var now = new DateTime(2026, 12, 19, 10, 0, 0, DateTimeKind.Utc);

        var transition = SrsScheduler.CalculateFlashcardCompletion(0, 2.50m, 0, now);

        Assert.Equal(1, transition.NextBoxLevel);
        Assert.Equal(now.AddMinutes(30), transition.NextReviewUtc);
        Assert.Equal(1, transition.NextRepetitions);
    }

    [Fact]
    public void ExamAnswerGrader_GradesSentenceOrderIgnoringSpacesAndNormalChoices()
    {
        var keys = new List<ExamQuestionAnswerKey>
        {
            new(1, ExamQuestionType.KanjiReading, "べんきょう"),
            new(2, ExamQuestionType.SentenceOrder, "私は毎日日本語を勉強します"),
            new(3, ExamQuestionType.GrammarFill, "ながら")
        };

        var submitted = new List<ExamSubmittedAnswer>
        {
            new(1, "  べんきょう "),
            new(2, "私 は 毎日 日本語 を 勉強します"),
            new(3, "ので")
        };

        var summary = ExamAnswerGrader.GradeExamSubmission(keys, submitted);

        Assert.Equal(3, summary.TotalQuestionsCount);
        Assert.Equal(2, summary.CorrectAnswersCount);
        Assert.Equal(66.67, summary.AccuracyPercentage);
        Assert.True(summary.GradedAnswers[0].IsCorrect);
        Assert.True(summary.GradedAnswers[1].IsCorrect);
        Assert.False(summary.GradedAnswers[2].IsCorrect);
    }

    [Theory]
    [InlineData(2, 100, KnowledgeNodeStatus.Learning)]
    [InlineData(3, 59, KnowledgeNodeStatus.Weak)]
    [InlineData(4, 60, KnowledgeNodeStatus.Growing)]
    [InlineData(5, 80, KnowledgeNodeStatus.Strong)]
    public void KnowledgeSkillClassifier_ClassifiesMasteryThresholds(
        int attempts,
        int score,
        KnowledgeNodeStatus expectedStatus)
    {
        Assert.Equal(expectedStatus, KnowledgeSkillClassifier.ClassifyNodeMastery(attempts, score));
    }

    [Fact]
    public void JapaneseTextParser_ExtractsUniqueOrderedKanjiAndDetectsKanjiOnlyItems()
    {
        var kanji = JapaneseTextParser.ExtractOrderedUniqueKanjiCharacters("日々勉強する毎日");

        Assert.Equal(["日", "勉", "強", "毎"], kanji);
        Assert.True(JapaneseTextParser.IsKanjiOnlyFolderItem("""{"_kitsuneItemType":"kanji"}"""));
        Assert.False(JapaneseTextParser.IsKanjiOnlyFolderItem("""{"_kitsuneItemType":"vocabulary"}"""));
        Assert.False(JapaneseTextParser.IsKanjiOnlyFolderItem(null));
    }

    [Fact]
    public void PasswordHashService_HashesVerifiesAndFlagsLegacyPlaceholder()
    {
        var service = new PasswordHashService();

        var hashed = service.HashPassword("Kitsune#2026!");

        Assert.True(service.VerifyPassword("Kitsune#2026!", hashed));
        Assert.False(service.VerifyPassword("WrongPassword", hashed));
        Assert.True(service.IsLegacyPlaceholderHash("SUPABASE_AUTH"));
        Assert.False(service.VerifyPassword("SUPABASE_AUTH", "SUPABASE_AUTH"));
    }

    [Fact]
    public async Task JwtTokenGenerator_ProducesValidSignedTokenWithClaimsAndRoles()
    {
        var testKey = Encoding.UTF8.GetBytes("unit-test-only-ephemeral-signing-key-32bytes!");
        var settings = new JwtSecuritySettings(testKey, "Kitsune.Api", "Kitsune.Clients", 60);
        var generator = new JwtTokenGenerator(settings);

        var generated = generator.GenerateAccessToken(
            new JwtUserClaims(42, "kitsune_tester", "tester@example.test", ["USER", "ADMIN"]));

        var handler = new JsonWebTokenHandler();
        var validation = await handler.ValidateTokenAsync(generated.AccessToken, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "Kitsune.Api",
            ValidateAudience = true,
            ValidAudience = "Kitsune.Clients",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = settings.CreateSigningKey(),
            ValidateLifetime = true
        });

        Assert.True(validation.IsValid);
        Assert.Equal("42", validation.Claims[ClaimTypes.NameIdentifier]?.ToString());
        Assert.Contains("ADMIN", validation.ClaimsIdentity.FindAll(ClaimTypes.Role).Select(c => c.Value));
    }

    [Fact]
    public void EnumDatabaseMapper_MapsMinigameAndExamTypesDeterministically()
    {
        Assert.Equal("BUBBLE_POP", EnumDatabaseMapper.ToDatabaseValue(MinigameType.BubblePop));
        Assert.Equal(MinigameType.KanaPath, EnumDatabaseMapper.ParseMinigameType("kana_path"));
        Assert.Equal("SENTENCE_ORDER", EnumDatabaseMapper.ToDatabaseValue(ExamQuestionType.SentenceOrder));
        Assert.Equal(ExamQuestionType.ReadingCompare, EnumDatabaseMapper.ParseExamQuestionType("READING_COMPARE"));
        Assert.Equal("comment_reply", EnumDatabaseMapper.ToDatabaseValue(NotificationType.CommentReply));
    }
}
