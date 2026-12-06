using RepForge.Data;

namespace RepForge.Services;

public sealed record LocalCoachInsight(string Category, string Title, string Reason, string Icon, string Evidence);

public static class TrainingCoachAnalyzer
{
    public static LocalCoachInsight? GetRecoveryInsight(IEnumerable<TrainingEntry> entries, DateTime today)
    {
        var start = today.Date.AddDays(-6);
        var recent = entries
            .Where(entry => entry.Date.Date >= start && entry.Date.Date <= today.Date)
            .ToList();
        var highEffort = recent.Count(entry => entry.Rpe >= 8);
        var climbingSessions = recent.Count(entry => entry.Kind == TrainingKind.Climbing);
        var workouts = recent.Count(entry => entry.Kind == TrainingKind.Workout);
        var highTrainingFrequency = climbingSessions >= 3 || recent.Count >= 5;

        if (recent.Count < 3 || (highEffort < 2 && !highTrainingFrequency))
        {
            return null;
        }

        return new LocalCoachInsight(
            "RECOVERY",
            "Plan an easier session or a rest day",
            highEffort >= 2
                ? "Several recent sessions were rated as hard. Consider an easy technique session or rest; your log does not capture sleep, soreness, or other recovery factors."
                : "You logged several recent sessions across your activities. Consider keeping an easy day or rest day in your plan; session counts alone do not show how recovered you feel.",
            "↻",
            $"{recent.Count} sessions since {start:MMM d} ({climbingSessions} climbing, {workouts} calisthenics); {highEffort} were rated RPE 8 or higher.");
    }

    public static IReadOnlyList<LocalCoachInsight> GetClimbingInsights(IEnumerable<TrainingEntry> entries, DateTime today)
    {
        var recentClimbs = ClimbingProgressAnalyzer.GetClimbs(entries)
            .Where(climb => climb.Date >= today.Date.AddDays(-89) && climb.Date <= today.Date)
            .ToList();
        if (recentClimbs.Count == 0) return [];

        var insights = new List<LocalCoachInsight>();
        var repeatedProjects = recentClimbs
            .Where(climb => climb.Outcome == ClimbOutcome.Project)
            .GroupBy(climb => (climb.Discipline, Grade: climb.Grade.Trim().ToUpperInvariant()))
            .Select(group =>
            {
                var records = group.ToList();
                return new
                {
                    Discipline = group.Key.Discipline,
                    Grade = records[0].Grade,
                    Count = records.Count,
                    SessionCount = records.Select(climb => climb.SessionId).Distinct().Count(),
                    Attempts = records.Sum(climb => climb.Attempts),
                    FirstDate = records.Min(climb => climb.Date),
                    LastDate = records.Max(climb => climb.Date)
                };
            })
            .Where(group => group.Count >= 2 && group.SessionCount >= 2 && group.Attempts >= 4)
            .OrderByDescending(group => group.Attempts)
            .ThenByDescending(group => group.Count)
            .FirstOrDefault();

        if (repeatedProjects is not null)
        {
            var discipline = DisciplineName(repeatedProjects.Discipline);
            insights.Add(new LocalCoachInsight(
                "CLIMBING PATTERN",
                $"Review repeated {discipline} projects near {repeatedProjects.Grade}",
                "You logged several projects at this grade across different sessions. Compare your climb notes and consider one specific technique to focus on next time; the log does not identify whether these were the same route.",
                "↗",
                $"{repeatedProjects.Count} project records across {repeatedProjects.SessionCount} sessions and {repeatedProjects.Attempts} attempts, from {repeatedProjects.FirstDate:MMM d} to {repeatedProjects.LastDate:MMM d} (last 90 days)."));
        }

        var boulders = recentClimbs.Where(climb => climb.Discipline == ClimbingDiscipline.Bouldering).ToList();
        var repeatedTechnique = boulders
            .SelectMany(climb => climb.TechniqueTags.Select(tag => new { Climb = climb, Tag = tag.Trim() }))
            .Where(item => !string.IsNullOrWhiteSpace(item.Tag))
            .GroupBy(item => item.Tag, StringComparer.OrdinalIgnoreCase)
            .Select(group => new
            {
                Tag = group.Key,
                Count = group.Count(),
                SessionCount = group.Select(item => item.Climb.SessionId).Distinct().Count()
            })
            .Where(group => group.Count >= 2 && group.SessionCount >= 2)
            .OrderByDescending(group => group.Count)
            .ThenByDescending(group => group.SessionCount)
            .FirstOrDefault();

        if (repeatedTechnique is not null)
        {
            insights.Add(new LocalCoachInsight(
                "TECHNIQUE NOTES",
                $"Review your {repeatedTechnique.Tag.ToLowerInvariant()} notes",
                "This tag appears repeatedly in your own climb notes. Tags alone do not show a weakness, but reviewing those entries may help you decide whether to keep practicing this technique.",
                "⌁",
                $"You tagged {repeatedTechnique.Tag} on {repeatedTechnique.Count} of {boulders.Count} logged boulders across {repeatedTechnique.SessionCount} sessions in the last 90 days."));
        }

        return insights;
    }

    public static LocalCoachInsight? GetActivityBalanceInsight(IEnumerable<TrainingEntry> entries, DateTime today)
    {
        var history = entries.ToList();
        var start = today.Date.AddDays(-29);
        var recent = history.Where(entry => entry.Date.Date >= start && entry.Date.Date <= today.Date).ToList();
        var climbingSessions = recent.Count(entry => entry.Kind == TrainingKind.Climbing);
        var workouts = recent.Count(entry => entry.Kind == TrainingKind.Workout);

        if (climbingSessions >= 3 && workouts == 0 && history.Any(entry => entry.Kind == TrainingKind.Workout))
        {
            return new LocalCoachInsight(
                "ACTIVITY BALANCE",
                "Your recent log is climbing-heavy",
                "If strength work is still part of your plan, consider your next scheduled calisthenics session. This is based on logged activity, not a judgment about training quality.",
                "⚖",
                $"The last 30 days contain {climbingSessions} climbing sessions and no workouts; you have {history.Count(entry => entry.Kind == TrainingKind.Workout)} workout(s) elsewhere in your history.");
        }

        if (workouts >= 3 && climbingSessions == 0 && history.Any(entry => entry.Kind == TrainingKind.Climbing))
        {
            return new LocalCoachInsight(
                "ACTIVITY BALANCE",
                "Your recent log is strength-heavy",
                "If climbing is still part of your plan, consider your next scheduled climbing session. This is based on logged activity, not a judgment about training quality.",
                "⚖",
                $"The last 30 days contain {workouts} workout(s) and no climbing sessions; you have {history.Count(entry => entry.Kind == TrainingKind.Climbing)} climbing session(s) elsewhere in your history.");
        }

        return null;
    }

    private static string DisciplineName(ClimbingDiscipline discipline) => discipline switch
    {
        ClimbingDiscipline.Bouldering => "bouldering",
        ClimbingDiscipline.Lead => "lead-climbing",
        _ => "top-rope"
    };
}
