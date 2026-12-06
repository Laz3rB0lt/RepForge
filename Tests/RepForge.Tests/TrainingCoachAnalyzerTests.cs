using RepForge.Data;
using RepForge.Services;

namespace RepForge.Tests;

public sealed class TrainingCoachAnalyzerTests
{
    [Fact]
    public void RecoveryInsightCombinesClimbingAndWorkoutEffort()
    {
        var today = new DateTime(2026, 12, 6);
        var entries = new[]
        {
            Session(today, TrainingKind.Climbing, -1, 8),
            Session(today, TrainingKind.Workout, -3, 9),
            Session(today, TrainingKind.Climbing, -5, 5)
        };

        var insight = TrainingCoachAnalyzer.GetRecoveryInsight(entries, today);

        Assert.NotNull(insight);
        Assert.Equal("RECOVERY", insight.Category);
        Assert.Contains("2 climbing, 1 calisthenics", insight.Evidence);
        Assert.Contains("2 were rated RPE 8 or higher", insight.Evidence);
        Assert.Contains("does not capture sleep, soreness", insight.Reason);
    }

    [Fact]
    public void RecoveryInsightRequiresEnoughSessionsAndHardEffort()
    {
        var today = new DateTime(2026, 12, 6);
        var onlyTwoSessions = new[]
        {
            Session(today, TrainingKind.Climbing, -1, 9),
            Session(today, TrainingKind.Workout, -2, 9)
        };
        var oneHardSession = new[]
        {
            Session(today, TrainingKind.Climbing, -1, 9),
            Session(today, TrainingKind.Workout, -2, 5),
            Session(today, TrainingKind.Climbing, -3, 5)
        };

        Assert.Null(TrainingCoachAnalyzer.GetRecoveryInsight(onlyTwoSessions, today));
        Assert.Null(TrainingCoachAnalyzer.GetRecoveryInsight(oneHardSession, today));
    }

    [Fact]
    public void RecoveryInsightIgnoresSessionsOutsideTheLastSevenDays()
    {
        var today = new DateTime(2026, 12, 6);
        var entries = new[]
        {
            Session(today, TrainingKind.Climbing, -7, 9),
            Session(today, TrainingKind.Workout, -8, 9),
            Session(today, TrainingKind.Climbing, -1, 5)
        };

        Assert.Null(TrainingCoachAnalyzer.GetRecoveryInsight(entries, today));
    }

    [Fact]
    public void RecoveryInsightAlsoNoticesFrequentCombinedTrainingWithoutHighEffortRatings()
    {
        var today = new DateTime(2026, 12, 6);
        var entries = new[]
        {
            Session(today, TrainingKind.Climbing, -1, 5),
            Session(today, TrainingKind.Workout, -2, 5),
            Session(today, TrainingKind.Climbing, -3, 5),
            Session(today, TrainingKind.Workout, -4, 5),
            Session(today, TrainingKind.Climbing, -5, 5)
        };

        var insight = TrainingCoachAnalyzer.GetRecoveryInsight(entries, today);

        Assert.NotNull(insight);
        Assert.Contains("3 climbing, 2 calisthenics", insight.Evidence);
        Assert.Contains("0 were rated RPE 8 or higher", insight.Evidence);
        Assert.Contains("session counts alone do not show", insight.Reason);
    }

    private static TrainingEntry Session(DateTime today, TrainingKind kind, int daysAgo, int rpe) => new()
    {
        Kind = kind,
        Date = today.AddDays(daysAgo),
        Rpe = rpe
    };
}
