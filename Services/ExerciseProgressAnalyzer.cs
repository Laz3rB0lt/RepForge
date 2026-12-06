using RepForge.Data;

namespace RepForge.Services;

public sealed record ExerciseSessionResult(
    string ExerciseName,
    string WorkoutName,
    DateTime Date,
    int CompletedSets,
    int BestRepetitions,
    int BestHoldSeconds,
    int RepetitionVolume,
    bool PerSide);

public sealed record ExerciseProgressInsight(string Category, string Title, string Reason, string Icon, string Evidence);

public static class ExerciseProgressAnalyzer
{
    public static IReadOnlyList<ExerciseSessionResult> GetSessions(IEnumerable<TrainingEntry> entries) =>
        entries
            .Where(entry => entry.Kind == TrainingKind.Workout)
            .SelectMany(entry => entry.ExerciseDetails
                .Where(exercise => !string.IsNullOrWhiteSpace(exercise.Name))
                .Select(exercise =>
                {
                    var completedSets = exercise.Sets.Where(set => set.Completed).ToList();
                    var repetitions = completedSets.Where(set => set.HoldSeconds == 0).ToList();
                    var holds = completedSets.Where(set => set.HoldSeconds > 0).ToList();

                    return new ExerciseSessionResult(
                        exercise.Name.Trim(),
                        entry.WorkoutName,
                        entry.Date.Date,
                        completedSets.Count,
                        repetitions.Select(set => set.Repetitions).DefaultIfEmpty().Max(),
                        holds.Select(set => set.HoldSeconds).DefaultIfEmpty().Max(),
                        repetitions.Sum(set => set.Repetitions * (exercise.PerSide ? 2 : 1)),
                        exercise.PerSide);
                }))
            .Where(session => session.CompletedSets > 0)
            .ToList();

    public static ExerciseProgressInsight? GetCoachInsight(IEnumerable<TrainingEntry> entries, DateTime today)
    {
        var insights = new List<(ExerciseProgressInsight Insight, double Change)>();
        var plateauInsights = new List<ExerciseProgressInsight>();
        var sessions = GetSessions(entries);

        foreach (var exerciseGroup in sessions.GroupBy(session => session.ExerciseName, StringComparer.OrdinalIgnoreCase))
        {
            var useHolds = exerciseGroup.Count(session => session.BestHoldSeconds > 0)
                > exerciseGroup.Count(session => session.BestRepetitions > 0);
            var observations = exerciseGroup
                .Select(session => (Session: session, Value: useHolds ? session.BestHoldSeconds : session.BestRepetitions))
                .Where(item => item.Value > 0)
                .OrderBy(item => item.Session.Date)
                .ToList();

            var recentStart = today.Date.AddDays(-29);
            var previousStart = today.Date.AddDays(-59);
            var recent = observations.Where(item => item.Session.Date >= recentStart && item.Session.Date <= today.Date).ToList();
            var previous = observations.Where(item => item.Session.Date >= previousStart && item.Session.Date < recentStart).ToList();

            if (recent.Count >= 2 && previous.Count >= 2)
            {
                var previousAverage = previous.Average(item => item.Value);
                var change = previousAverage > 0
                    ? (recent.Average(item => item.Value) - previousAverage) / previousAverage
                    : 0;

                if (change >= 0.1)
                {
                    var unit = useHolds ? "seconds" : "reps";
                    insights.Add((
                        new ExerciseProgressInsight(
                            "STRENGTH PROGRESS",
                            $"{exerciseGroup.Key} is trending up",
                            $"Your average best set over the last 30 days is up about {change:P0} from the previous 30 days ({unit}). Keep the progression gradual and maintain controlled form.",
                            "↗",
                            $"Compared {recent.Count} detailed workout records from the last 30 days with {previous.Count} from the 30 days before that."),
                        change));
                }
            }

            var lastFour = observations
                .Where(item => item.Session.Date >= today.Date.AddDays(-89) && item.Session.Date <= today.Date)
                .TakeLast(4)
                .ToList();
            if (lastFour.Count == 4 && lastFour.Max(item => item.Value) > 0
                && (lastFour.Max(item => item.Value) - lastFour.Min(item => item.Value)) / (double)lastFour.Max(item => item.Value) <= 0.05)
            {
                plateauInsights.Add(new ExerciseProgressInsight(
                    "STRENGTH PROGRESS",
                    $"{exerciseGroup.Key} has been steady",
                    $"Your last four logged results were within 5% of one another ({(useHolds ? "seconds" : "reps")}). If the movement feels solid, consider a small, manageable progression.",
                    "⌁",
                    $"Based on four completed-set records during the last 90 days."));
            }
        }

        return insights.OrderByDescending(item => item.Change).Select(item => item.Insight).FirstOrDefault()
            ?? plateauInsights.FirstOrDefault();
    }
}
