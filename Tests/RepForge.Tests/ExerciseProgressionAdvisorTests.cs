using RepForge.Data;
using RepForge.Services;

namespace RepForge.Tests;

public sealed class ExerciseProgressionAdvisorTests
{
    [Fact]
    public void TwoRecentCompleteSessionsAddOneRepWithoutAddingSets()
    {
        var today = new DateTime(2026, 12, 6);
        var history = new[]
        {
            Workout(today, "Push-ups", 8, 3, 4),
            Workout(today, "Push-ups", 8, 3, 1)
        };

        var exercise = RecommendedExercise(new UserProfile(), history, today, "Push-ups");

        Assert.Equal(9, exercise.Repetitions);
        Assert.Equal(3, exercise.Sets);
        Assert.Contains("last two detailed sessions", exercise.ProgressionEvidence);
        Assert.Contains("Try 9 reps per set", exercise.ProgressionEvidence);
    }

    [Fact]
    public void IncompleteRecentSessionKeepsTargetAndOffersEasierOption()
    {
        var today = new DateTime(2026, 12, 6);
        var history = new[]
        {
            Workout(today, "Push-ups", 8, 3, 4),
            Workout(today, "Push-ups", 8, 2, 1)
        };

        var exercise = RecommendedExercise(new UserProfile(), history, today, "Push-ups");

        Assert.Equal(8, exercise.Repetitions);
        Assert.Contains("2 of 3 target sets", exercise.ProgressionEvidence);
        Assert.Contains("try Incline push-ups", exercise.ProgressionEvidence);
    }

    [Fact]
    public void OneCompleteSessionIsRepeatedBeforeProgression()
    {
        var today = new DateTime(2026, 12, 6);
        var history = new[] { Workout(today, "Push-ups", 8, 3, 1) };

        var exercise = RecommendedExercise(new UserProfile(), history, today, "Push-ups");

        Assert.Equal(8, exercise.Repetitions);
        Assert.Contains("one recent session", exercise.ProgressionEvidence);
        Assert.Contains("Repeat 3 × 8 reps once more", exercise.ProgressionEvidence);
    }

    [Fact]
    public void HoldsProgressByFiveSecondsAfterTwoCompleteSessions()
    {
        var today = new DateTime(2026, 12, 6);
        var history = new[]
        {
            Workout(today, "Active hangs", 15, 3, 4, isHold: true),
            Workout(today, "Active hangs", 15, 3, 1, isHold: true)
        };
        var profile = new UserProfile { Equipment = ["pull-up-bar"] };

        var exercise = RecommendedExercise(profile, history, today, "Active hangs");

        Assert.Equal(20, exercise.HoldSeconds);
        Assert.Equal(3, exercise.Sets);
        Assert.Contains("Try 20s holds", exercise.ProgressionEvidence);
    }

    [Fact]
    public void OldSessionDoesNotPersonalizeTheRecommendation()
    {
        var today = new DateTime(2026, 12, 6);
        var history = new[] { Workout(today, "Push-ups", 8, 3, 100) };

        var exercise = RecommendedExercise(new UserProfile(), history, today, "Push-ups");

        Assert.Equal(8, exercise.Repetitions);
        Assert.Empty(exercise.ProgressionEvidence);
    }

    private static ExercisePrescription RecommendedExercise(
        UserProfile profile,
        IEnumerable<TrainingEntry> history,
        DateTime today,
        string exerciseName) =>
        CalisthenicsWorkoutRecommender
            .Recommend(profile, history, today)
            .SelectMany(recommendation => recommendation.Exercises)
            .Single(exercise => exercise.Name == exerciseName);

    private static TrainingEntry Workout(
        DateTime today,
        string exerciseName,
        int target,
        int completedSets,
        int daysAgo,
        bool isHold = false) =>
        new()
        {
            Kind = TrainingKind.Workout,
            Date = today.AddDays(-daysAgo),
            WorkoutName = "Progression test",
            ExerciseDetails =
            [
                new LoggedExercise
                {
                    Name = exerciseName,
                    TargetSets = 3,
                    TargetRepetitions = isHold ? 0 : target,
                    TargetHoldSeconds = isHold ? target : 0,
                    Sets = Enumerable.Range(1, 3)
                        .Select(number => new LoggedExerciseSet
                        {
                            Number = number,
                            Repetitions = isHold ? 0 : target,
                            HoldSeconds = isHold ? target : 0,
                            Completed = number <= completedSets
                        })
                        .ToList()
                }
            ]
        };
}
