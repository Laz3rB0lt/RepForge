using RepForge.Data;

namespace RepForge.Services;

public static class ExerciseProgressionAdvisor
{
    public static CalisthenicsRecommendation Personalize(
        CalisthenicsRecommendation recommendation,
        IEnumerable<TrainingEntry> history,
        DateTime today)
    {
        var entries = history
            .Select((entry, index) => new IndexedEntry(entry, index))
            .ToList();

        var exercises = recommendation.Exercises
            .Select(prescription => PersonalizeExercise(prescription, entries, today.Date))
            .ToList();

        return recommendation with { Exercises = exercises };
    }

    private static ExercisePrescription PersonalizeExercise(
        ExercisePrescription prescription,
        IReadOnlyList<IndexedEntry> entries,
        DateTime today)
    {
        var start = today.AddDays(-89);
        var observations = entries
            .Where(item => item.Entry.Kind == TrainingKind.Workout
                && item.Entry.Date.Date >= start
                && item.Entry.Date.Date <= today)
            .Select(item => new
            {
                item.Entry.Date,
                item.Index,
                Exercise = item.Entry.ExerciseDetails.LastOrDefault(exercise =>
                    string.Equals(exercise.Name.Trim(), prescription.Name, StringComparison.OrdinalIgnoreCase))
            })
            .Where(item => item.Exercise is not null)
            .OrderByDescending(item => item.Date.Date)
            .ThenByDescending(item => item.Index)
            .Take(2)
            .ToList();

        if (observations.Count == 0)
        {
            return prescription;
        }

        var completed = observations
            .Select(item => MeetsTarget(item.Exercise!, prescription))
            .ToList();
        if (observations.Count == 2 && completed.All(metTarget => metTarget))
        {
            if (prescription.HoldSeconds > 0 && prescription.HoldSeconds <= 3595)
            {
                var nextHold = prescription.HoldSeconds + 5;
                return prescription with
                {
                    HoldSeconds = nextHold,
                    ProgressionEvidence = $"From your log: the last two detailed sessions met all {prescription.Sets} × {prescription.HoldSeconds}s holds. Try {nextHold}s holds with the same sets."
                };
            }

            if (prescription.Repetitions is > 0 and < 1000)
            {
                var nextRepetitions = prescription.Repetitions + 1;
                return prescription with
                {
                    Repetitions = nextRepetitions,
                    ProgressionEvidence = $"From your log: the last two detailed sessions met all {prescription.Sets} × {prescription.Repetitions} rep sets. Try {nextRepetitions} reps per set; keep the set count unchanged."
                };
            }
        }

        var latest = observations[0];
        var completedSetCount = CountSetsAtTarget(latest.Exercise!, prescription);
        var target = prescription.HoldSeconds > 0
            ? $"{prescription.HoldSeconds}s holds"
            : $"{prescription.Repetitions} reps";

        if (!completed[0])
        {
            var alternative = string.IsNullOrWhiteSpace(prescription.EasierAlternative)
                ? "keep the target steady"
                : $"keep the target steady or try {prescription.EasierAlternative}";
            return prescription with
            {
                ProgressionEvidence = $"From your log: on {latest.Date:MMM d}, {completedSetCount} of {prescription.Sets} target sets met {target}. {alternative}."
            };
        }

        var historyNote = observations.Count == 1
            ? $"one recent session ({latest.Date:MMM d}) met the target"
            : $"the latest session ({latest.Date:MMM d}) met the target, but not both of the last two";
        return prescription with
        {
            ProgressionEvidence = $"From your log: {historyNote}. Repeat {prescription.Sets} × {target} once more before increasing."
        };
    }

    private static bool MeetsTarget(LoggedExercise exercise, ExercisePrescription prescription) =>
        exercise.TargetSets >= prescription.Sets
        && (prescription.HoldSeconds > 0
            ? exercise.TargetHoldSeconds >= prescription.HoldSeconds
            : exercise.TargetRepetitions >= prescription.Repetitions)
        && CountSetsAtTarget(exercise, prescription) == prescription.Sets;

    private static int CountSetsAtTarget(LoggedExercise exercise, ExercisePrescription prescription) =>
        exercise.Sets
            .Take(prescription.Sets)
            .Count(set => set.Completed
                && (prescription.HoldSeconds > 0
                    ? set.HoldSeconds >= prescription.HoldSeconds
                    : set.Repetitions >= prescription.Repetitions));

    private sealed record IndexedEntry(TrainingEntry Entry, int Index);
}
