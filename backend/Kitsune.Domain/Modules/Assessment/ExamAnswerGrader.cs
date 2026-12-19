using System.Text;
using Kitsune.Domain.Enums;

namespace Kitsune.Domain.Modules.Assessment;

public sealed record ExamQuestionAnswerKey(
    long QuestionId,
    ExamQuestionType QuestionType,
    string CorrectAnswer);

public sealed record ExamSubmittedAnswer(
    long QuestionId,
    string? SelectedAnswer);

public sealed record GradedExamAnswer(
    long QuestionId,
    string? SelectedAnswer,
    string CorrectAnswer,
    bool IsCorrect);

public sealed record GradedExamSummary(
    int TotalQuestionsCount,
    int CorrectAnswersCount,
    double AccuracyPercentage,
    IReadOnlyList<GradedExamAnswer> GradedAnswers);

public static class ExamAnswerGrader
{
    public static GradedExamSummary GradeExamSubmission(
        IReadOnlyList<ExamQuestionAnswerKey> answerKeys,
        IReadOnlyList<ExamSubmittedAnswer> submittedAnswers)
    {
        var submittedByQuestionId = submittedAnswers
            .GroupBy(answer => answer.QuestionId)
            .ToDictionary(group => group.Key, group => group.Last().SelectedAnswer);

        var gradedList = new List<GradedExamAnswer>(answerKeys.Count);
        var correctCount = 0;

        foreach (var answerKey in answerKeys)
        {
            submittedByQuestionId.TryGetValue(answerKey.QuestionId, out var selectedAnswer);
            var isCorrect = EvaluateSingleQuestionAnswer(
                answerKey.QuestionType,
                selectedAnswer,
                answerKey.CorrectAnswer);

            if (isCorrect)
            {
                correctCount++;
            }

            gradedList.Add(new GradedExamAnswer(
                answerKey.QuestionId,
                selectedAnswer,
                answerKey.CorrectAnswer,
                isCorrect));
        }

        var accuracy = answerKeys.Count == 0
            ? 0d
            : Math.Round((double)correctCount / answerKeys.Count * 100d, 2);

        return new GradedExamSummary(answerKeys.Count, correctCount, accuracy, gradedList);
    }

    public static bool EvaluateSingleQuestionAnswer(
        ExamQuestionType questionType,
        string? selectedAnswer,
        string correctAnswer)
    {
        if (string.IsNullOrWhiteSpace(selectedAnswer))
        {
            return false;
        }

        if (questionType == ExamQuestionType.SentenceOrder)
        {
            return string.Equals(
                StripAllWhitespace(selectedAnswer),
                StripAllWhitespace(correctAnswer),
                StringComparison.OrdinalIgnoreCase);
        }

        return string.Equals(
            selectedAnswer.Trim(),
            correctAnswer.Trim(),
            StringComparison.OrdinalIgnoreCase);
    }

    private static string StripAllWhitespace(string input)
    {
        var builder = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            if (!char.IsWhiteSpace(ch))
            {
                builder.Append(ch);
            }
        }

        return builder.ToString();
    }
}
