using Kitsune.Domain.Enums;

namespace Kitsune.Domain.Modules.Learning;

public sealed record SrsScheduleTransition(
    int PreviousBoxLevel,
    int NextBoxLevel,
    decimal PreviousEaseFactor,
    decimal NextEaseFactor,
    int IntervalDays,
    int NextRepetitions,
    SrsRating Rating,
    DateTime NextReviewUtc,
    DateTime ReviewedAtUtc);

public static class SrsScheduler
{
    public const int MinBoxLevel = 0;
    public const int MaxBoxLevel = 7;
    public const decimal DefaultEaseFactor = 2.50m;

    public static SrsScheduleTransition CalculateFlashcardCompletion(
        int currentBoxLevel,
        decimal currentEaseFactor,
        int currentRepetitions,
        DateTime utcNow)
    {
        var clampedBox = Math.Clamp(currentBoxLevel, MinBoxLevel, MaxBoxLevel);
        var nextBox = clampedBox == 0 ? 1 : clampedBox;
        var (delay, intervalDays) = GetScheduleIntervalForBoxLevel(nextBox);
        var nextRepetitions = Math.Max(currentRepetitions, 1);

        return new SrsScheduleTransition(
            clampedBox,
            nextBox,
            currentEaseFactor,
            DefaultEaseFactor,
            intervalDays,
            nextRepetitions,
            SrsRating.Good,
            utcNow.Add(delay),
            utcNow);
    }

    public static SrsScheduleTransition CalculateQuizReviewTransition(
        int currentBoxLevel,
        decimal currentEaseFactor,
        int currentRepetitions,
        bool isCorrect,
        DateTime utcNow)
    {
        var clampedBox = Math.Clamp(currentBoxLevel, MinBoxLevel, MaxBoxLevel);
        var nextBox = isCorrect
            ? Math.Min(clampedBox + 1, MaxBoxLevel)
            : CalculateDemotedBoxLevel(clampedBox);

        var (delay, intervalDays) = GetScheduleIntervalForBoxLevel(nextBox);
        var nextRepetitions = CalculateNextRepetitions(clampedBox, nextBox, currentRepetitions, isCorrect);
        var rating = isCorrect ? SrsRating.Good : SrsRating.Again;

        return new SrsScheduleTransition(
            clampedBox,
            nextBox,
            currentEaseFactor,
            DefaultEaseFactor,
            intervalDays,
            nextRepetitions,
            rating,
            utcNow.Add(delay),
            utcNow);
    }

    public static (TimeSpan Delay, int IntervalDays) GetScheduleIntervalForBoxLevel(int boxLevel) =>
        Math.Clamp(boxLevel, MinBoxLevel, MaxBoxLevel) switch
        {
            0 => (TimeSpan.Zero, 0),
            1 => (TimeSpan.FromMinutes(30), 1),
            2 => (TimeSpan.FromHours(8), 1),
            3 => (TimeSpan.FromDays(2), 2),
            4 => (TimeSpan.FromDays(5), 5),
            5 => (TimeSpan.FromDays(10), 10),
            6 => (TimeSpan.FromDays(21), 21),
            _ => (TimeSpan.FromDays(60), 60)
        };

    private static int CalculateDemotedBoxLevel(int currentBoxLevel) => currentBoxLevel switch
    {
        <= 2 => 1,
        3 => 2,
        4 => 3,
        5 => 4,
        6 => 4,
        _ => 5
    };

    private static int CalculateNextRepetitions(
        int currentBoxLevel,
        int nextBoxLevel,
        int currentRepetitions,
        bool isCorrect)
    {
        if (!isCorrect)
        {
            return Math.Max(0, currentBoxLevel - nextBoxLevel);
        }

        if (currentBoxLevel >= nextBoxLevel)
        {
            return Math.Max(currentRepetitions + 1, currentBoxLevel + 1);
        }

        return 1;
    }
}
