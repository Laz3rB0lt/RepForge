namespace RepForge.Data;

public sealed class TrainingData
{
    public int SchemaVersion { get; set; } = 1;
    public UserProfile Profile { get; set; } = new();
    public TrainingSchedule Schedule { get; set; } = TrainingSchedule.CreateDefault();
    public List<TrainingEntry> Entries { get; set; } = [];
}

public sealed class UserProfile
{
    public string Name { get; set; } = "Athlete";
    public List<string> Equipment { get; set; } = [];
}

public sealed record EquipmentOption(string Id, string Name);

public static class EquipmentCatalog
{
    public static IReadOnlyList<EquipmentOption> Options { get; } =
    [
        new("pull-up-bar", "Pull-up bar"),
        new("resistance-bands", "Resistance bands"),
        new("dip-bars", "Dip bars"),
        new("gymnastic-rings", "Gymnastic rings"),
        new("parallettes", "Parallettes"),
        new("dumbbells", "Dumbbells"),
        new("bench-chair", "Bench or sturdy chair")
    ];
}

public sealed class TrainingSchedule
{
    public List<string> Activities { get; set; } =
    [
        "Climbing",
        "Calisthenics A",
        "Climbing",
        "Recovery",
        "Climbing",
        "Recovery",
        "Calisthenics B"
    ];

    public static TrainingSchedule CreateDefault() => new();
}

public enum TrainingKind
{
    Climbing,
    Workout
}

public enum ClimbingDiscipline
{
    Bouldering,
    Lead,
    TopRope
}

public enum ClimbOutcome
{
    Project,
    Send,
    Flash
}

public sealed class TrainingEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public TrainingKind Kind { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public int DurationMinutes { get; set; }
    public int Rpe { get; set; } = 5;
    public string Notes { get; set; } = string.Empty;
    public ClimbingDiscipline Discipline { get; set; }
    public string Grade { get; set; } = string.Empty;
    public int Attempts { get; set; }
    public int Sends { get; set; }
    public string WorkoutName { get; set; } = string.Empty;
    public int ExerciseCount { get; set; }
    public int Sets { get; set; }
    public int Repetitions { get; set; }
    public List<LoggedExercise> ExerciseDetails { get; set; } = [];
    public List<ClimbRecord> Climbs { get; set; } = [];
    public string WarmUp { get; set; } = string.Empty;
    public string CoolDown { get; set; } = string.Empty;
    public string Progression { get; set; } = string.Empty;
}

public sealed class ClimbRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Grade { get; set; } = string.Empty;
    public int Attempts { get; set; } = 1;
    public int Falls { get; set; }
    public ClimbOutcome Outcome { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<string> TechniqueTags { get; set; } = [];
}

public sealed class LoggedExercise
{
    public string Name { get; set; } = string.Empty;
    public int TargetSets { get; set; }
    public int TargetRepetitions { get; set; }
    public int TargetHoldSeconds { get; set; }
    public bool PerSide { get; set; }
    public string Note { get; set; } = string.Empty;
    public int RestSeconds { get; set; } = 60;
    public string TechniqueCue { get; set; } = string.Empty;
    public string EasierAlternative { get; set; } = string.Empty;
    public string HarderAlternative { get; set; } = string.Empty;
    public string ProgressionEvidence { get; set; } = string.Empty;
    public List<LoggedExerciseSet> Sets { get; set; } = [];
}

public sealed class LoggedExerciseSet
{
    public int Number { get; set; }
    public int Repetitions { get; set; }
    public int HoldSeconds { get; set; }
    public bool Completed { get; set; }
}
