using RepForge.Data;

namespace RepForge.Services;

public sealed record ClimbingProgressEntry(
    Guid SessionId,
    DateTime Date,
    ClimbingDiscipline Discipline,
    string Grade,
    int? GradeRank,
    int Attempts,
    int Falls,
    ClimbOutcome Outcome,
    string Notes,
    IReadOnlyList<string> TechniqueTags)
{
    public bool Completed => Outcome != ClimbOutcome.Project;
}

public static class ClimbingProgressAnalyzer
{
    private static readonly string[] FontainebleauGrades =
    [
        "2", "3", "4", "5", "5+", "6A", "6A+", "6B", "6B+", "6C", "6C+",
        "7A", "7A+", "7B", "7B+", "7C", "7C+", "8A", "8A+", "8B", "8B+",
        "8C", "8C+", "9A", "9A+", "9B", "9B+", "9C"
    ];

    private static readonly string[] FrenchSportGrades =
    [
        "3", "3+", "4", "4+", "5A", "5A+", "5B", "5B+", "5C", "5C+",
        "6A", "6A+", "6B", "6B+", "6C", "6C+", "7A", "7A+", "7B", "7B+",
        "7C", "7C+", "8A", "8A+", "8B", "8B+", "8C", "8C+", "9A", "9A+",
        "9B", "9B+", "9C"
    ];

    public static IReadOnlyList<ClimbingProgressEntry> GetClimbs(IEnumerable<TrainingEntry> entries) =>
        entries
            .Where(entry => entry.Kind == TrainingKind.Climbing)
            .SelectMany(entry => entry.Climbs.Select(climb => new ClimbingProgressEntry(
                entry.Id,
                entry.Date.Date,
                entry.Discipline,
                climb.Grade,
                GetGradeRank(entry.Discipline, climb.Grade),
                climb.Attempts,
                climb.Falls,
                climb.Outcome,
                climb.Notes,
                climb.TechniqueTags)))
            .ToList();

    public static int? GetGradeRank(ClimbingDiscipline discipline, string grade)
    {
        var grades = discipline == ClimbingDiscipline.Bouldering ? FontainebleauGrades : FrenchSportGrades;
        var normalized = grade.Trim().Replace(" ", string.Empty).ToUpperInvariant();
        var index = Array.FindIndex(grades, item => string.Equals(item, normalized, StringComparison.OrdinalIgnoreCase));
        return index < 0 ? null : index + 1;
    }

    public static string HardestCompletedGrade(ClimbingDiscipline discipline, IEnumerable<ClimbRecord> climbs) =>
        climbs
            .Where(climb => climb.Outcome != ClimbOutcome.Project)
            .Select(climb => (Climb: climb, Rank: GetGradeRank(discipline, climb.Grade)))
            .Where(item => item.Rank.HasValue)
            .OrderByDescending(item => item.Rank)
            .Select(item => item.Climb.Grade.Trim())
            .FirstOrDefault() ?? string.Empty;
}
