using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace RepForge.Data;

public sealed class TrainingDataStore(IJSRuntime jsRuntime)
{
    private static readonly JsonSerializerOptions BackupOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<TrainingData> LoadAsync()
    {
        var stored = await jsRuntime.InvokeAsync<TrainingData?>("repForgeStorage.load");
        return Normalize(stored ?? new TrainingData());
    }

    public Task SaveAsync(TrainingData data)
    {
        data.SchemaVersion = 1;
        Normalize(data);
        Validate(data);
        return jsRuntime.InvokeVoidAsync("repForgeStorage.save", data).AsTask();
    }

    public string Export(TrainingData data) => JsonSerializer.Serialize(Normalize(data), BackupOptions);

    public TrainingData Import(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object
            || !(root.TryGetProperty("schemaVersion", out var version)
                || root.TryGetProperty("SchemaVersion", out version))
            || version.ValueKind != JsonValueKind.Number
            || !version.TryGetInt32(out var schemaVersion)
            || schemaVersion != 1)
        {
            throw new InvalidDataException("This file is not a supported RepForge backup (expected version 1).");
        }

        var data = JsonSerializer.Deserialize<TrainingData>(json, BackupOptions)
            ?? throw new InvalidDataException("The selected file does not contain a RepForge backup.");

        if (data.SchemaVersion != 1)
        {
            throw new InvalidDataException($"Backup version {data.SchemaVersion} is not supported.");
        }

        if (data.Entries?.Any(entry => entry is null) == true)
        {
            throw new InvalidDataException("The backup contains an empty training record.");
        }
        if (data.Entries?.Any(entry => entry.ExerciseDetails?.Any(exercise =>
                exercise is null || exercise.Sets?.Any(set => set is null) == true) == true) == true)
        {
            throw new InvalidDataException("The backup contains an empty exercise or set record.");
        }
        if (data.Entries?.Any(entry => entry.Climbs?.Any(climb => climb is null) == true) == true)
        {
            throw new InvalidDataException("The backup contains an empty climb record.");
        }

        Normalize(data);
        Validate(data);
        return data;
    }

    public Task DownloadBackupAsync(string json) =>
        jsRuntime.InvokeVoidAsync("repForgeStorage.download", "repforge-backup.json", json).AsTask();

    private static void Validate(TrainingData data)
    {
        if (data.Entries.Count > 10000
            || data.Profile.Name.Length > 40
            || data.Profile.Equipment.Count > 20
            || data.Profile.Equipment.Any(item => item.Length > 40)
            || data.Entries.Any(entry => entry.DurationMinutes is < 0 or > 1440
                || entry.Rpe is < 1 or > 10
                || entry.Attempts < 0
                || entry.Sends < 0
                || entry.Sends > entry.Attempts
                || entry.ExerciseCount is < 0 or > 30
                || entry.Sets < 0
                || entry.Repetitions < 0
                || entry.Notes.Length > 1000
                || entry.WarmUp.Length > 500
                || entry.CoolDown.Length > 500
                || entry.Progression.Length > 500
                || entry.Grade.Length > 20
                || entry.WorkoutName.Length > 60
                || !Enum.IsDefined(entry.Kind)
                || !Enum.IsDefined(entry.Discipline)
                || entry.Climbs.Count > 100
                || (entry.Kind == TrainingKind.Workout && entry.Climbs.Count > 0)
                || (entry.Kind == TrainingKind.Climbing && entry.ExerciseDetails.Count > 0)
                || entry.Climbs.Any(climb => climb.Grade.Length is 0 or > 20
                    || climb.Attempts is < 1 or > 1000
                    || climb.Falls is < 0 or > 1000
                    || climb.Falls > climb.Attempts
                    || climb.Notes.Length > 500
                    || !Enum.IsDefined(climb.Outcome)
                    || (entry.Discipline != ClimbingDiscipline.Bouldering && climb.Outcome == ClimbOutcome.Flash)
                    || (entry.Discipline == ClimbingDiscipline.Bouldering && climb.Outcome == ClimbOutcome.Flash && climb.Attempts != 1)
                    || climb.TechniqueTags.Count > 12
                    || climb.TechniqueTags.Any(tag => tag.Length is 0 or > 40))
                || entry.ExerciseDetails.Count > 30
                || entry.ExerciseDetails.Any(exercise => exercise.Name.Length is 0 or > 80
                    || exercise.TargetSets is < 0 or > 50
                    || exercise.TargetRepetitions is < 0 or > 1000
                    || exercise.TargetHoldSeconds is < 0 or > 3600
                    || exercise.Note.Length > 250
                    || exercise.RestSeconds is < 0 or > 600
                    || exercise.TechniqueCue.Length > 250
                    || exercise.EasierAlternative.Length > 250
                    || exercise.HarderAlternative.Length > 250
                    || exercise.ProgressionEvidence.Length > 500
                    || exercise.Sets.Count > 50
                    || exercise.Sets.Any(set => set.Number is < 1 or > 50
                        || set.Repetitions is < 0 or > 1000
                        || set.HoldSeconds is < 0 or > 3600))))
        {
            throw new InvalidDataException("The backup contains training records with invalid values.");
        }
    }

    private static TrainingData Normalize(TrainingData data)
    {
        data.Profile ??= new UserProfile();
        data.Profile.Name = string.IsNullOrWhiteSpace(data.Profile.Name) ? "Athlete" : data.Profile.Name.Trim();
        data.Profile.Equipment ??= [];
        data.Profile.Equipment = data.Profile.Equipment
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(20)
            .ToList();
        data.Schedule ??= TrainingSchedule.CreateDefault();
        data.Schedule.Activities ??= [];

        var defaults = TrainingSchedule.CreateDefault().Activities;
        while (data.Schedule.Activities.Count < 7)
        {
            data.Schedule.Activities.Add(defaults[data.Schedule.Activities.Count]);
        }

        if (data.Schedule.Activities.Count > 7)
        {
            data.Schedule.Activities = data.Schedule.Activities.Take(7).ToList();
        }

        for (var index = 0; index < data.Schedule.Activities.Count; index++)
        {
            if (!defaults.Contains(data.Schedule.Activities[index], StringComparer.OrdinalIgnoreCase))
            {
                data.Schedule.Activities[index] = defaults[index];
            }
        }

        data.Entries ??= [];
        foreach (var entry in data.Entries)
        {
            entry.Notes ??= string.Empty;
            entry.Grade ??= string.Empty;
            entry.WorkoutName ??= string.Empty;
            entry.WarmUp ??= string.Empty;
            entry.CoolDown ??= string.Empty;
            entry.Progression ??= string.Empty;
            entry.Climbs ??= [];
            foreach (var climb in entry.Climbs)
            {
                climb.Grade ??= string.Empty;
                climb.Notes ??= string.Empty;
                climb.TechniqueTags ??= [];
                climb.TechniqueTags = climb.TechniqueTags
                    .Where(tag => !string.IsNullOrWhiteSpace(tag))
                    .Select(tag => tag.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(12)
                    .ToList();
            }
            entry.ExerciseDetails ??= [];
            foreach (var exercise in entry.ExerciseDetails)
            {
                exercise.Name ??= string.Empty;
                exercise.Note ??= string.Empty;
                exercise.TechniqueCue ??= string.Empty;
                exercise.EasierAlternative ??= string.Empty;
                exercise.HarderAlternative ??= string.Empty;
                exercise.ProgressionEvidence ??= string.Empty;
                exercise.Sets ??= [];
            }
        }

        return data;
    }
}
