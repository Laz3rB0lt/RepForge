using RepForge.Data;

namespace RepForge.Services;

public sealed record ExercisePrescription(
    string Name,
    int Sets,
    int Repetitions,
    int HoldSeconds = 0,
    string Note = "",
    bool PerSide = false,
    int RestSeconds = 60,
    string TechniqueCue = "",
    string EasierAlternative = "",
    string HarderAlternative = "",
    string ProgressionEvidence = "");

public sealed record CalisthenicsRecommendation(
    string Name,
    string Focus,
    string Reason,
    IReadOnlyList<string> Equipment,
    IReadOnlyList<ExercisePrescription> Exercises,
    int DurationMinutes,
    string Effort,
    string WarmUp,
    string CoolDown,
    string Progression);

public static class CalisthenicsWorkoutRecommender
{
    public static IReadOnlyList<CalisthenicsRecommendation> Recommend(
        UserProfile profile,
        IEnumerable<TrainingEntry>? history = null,
        DateTime? today = null)
    {
        var selectedEquipment = profile.Equipment.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var recommendations = new List<CalisthenicsRecommendation>
        {
            new(
                "Push & shoulders",
                "Upper body",
                "A push-focused strength session using bodyweight only.",
                [],
                [
                    new("Push-ups", 3, 8, RestSeconds: 75, TechniqueCue: "Keep a straight line from head to heels; lower under control.", EasierAlternative: "Incline push-ups", HarderAlternative: "Feet-elevated push-ups"),
                    new("Close-grip push-ups", 2, 8, RestSeconds: 75, TechniqueCue: "Keep hands under your shoulders and elbows at a comfortable angle.", EasierAlternative: "Incline close-grip push-ups", HarderAlternative: "Slow-tempo close-grip push-ups"),
                    new("Pike push-ups", 2, 6, RestSeconds: 90, TechniqueCue: "Keep hips high and lower your head between your hands.", EasierAlternative: "Pike hold", HarderAlternative: "Feet-elevated pike push-ups"),
                    new("Plank", 2, 0, 25, RestSeconds: 60, TechniqueCue: "Brace gently and keep hips level.", EasierAlternative: "Knee plank", HarderAlternative: "Long-lever plank")
                ],
                30,
                "Moderate · RPE 5–7",
                "3–5 minutes of easy shoulder circles, wall slides, and incline push-ups.",
                "Use comfortable chest and shoulder mobility; do not force a stretch.",
                "When every set feels controlled, add 1–2 reps or use one harder variation, not both at once."),
            new(
                "Legs & core",
                "Lower body",
                "Train single-leg control, hips, and trunk with no equipment.",
                [],
                [
                    new("Bodyweight squats", 3, 10, RestSeconds: 75, TechniqueCue: "Use a comfortable depth and keep your feet planted.", EasierAlternative: "Sit-to-stand from a chair", HarderAlternative: "Paused squats"),
                    new("Reverse lunges", 2, 8, Note: "per side", PerSide: true, RestSeconds: 75, TechniqueCue: "Step back far enough to stay balanced; use support if needed.", EasierAlternative: "Supported split squats", HarderAlternative: "Add reps gradually"),
                    new("Glute bridges", 3, 12, RestSeconds: 60, TechniqueCue: "Squeeze your glutes without arching your lower back.", EasierAlternative: "Short-range glute bridges", HarderAlternative: "Single-leg glute bridges"),
                    new("Dead bugs", 2, 8, Note: "per side", PerSide: true, RestSeconds: 45, TechniqueCue: "Move slowly and keep your lower back comfortable against the floor.", EasierAlternative: "Heel taps", HarderAlternative: "Long-lever dead bugs")
                ],
                30,
                "Moderate · RPE 5–7",
                "3–5 minutes of easy marching, hip hinges, and comfortable leg swings.",
                "Walk easily for a few minutes and move hips and ankles through a comfortable range.",
                "Add reps gradually before choosing a harder variation."),
            new(
                "Core control",
                "Trunk stability",
                "A short bodyweight option for bracing and body-position practice.",
                [],
                [
                    new("Dead bugs", 3, 8, Note: "per side", PerSide: true, RestSeconds: 45, TechniqueCue: "Move opposite arm and leg while keeping your trunk still.", EasierAlternative: "Heel taps", HarderAlternative: "Long-lever dead bugs"),
                    new("Side plank", 2, 0, 20, Note: "per side", PerSide: true, RestSeconds: 45, TechniqueCue: "Keep your shoulder stacked over your elbow and hips lifted.", EasierAlternative: "Bent-knee side plank", HarderAlternative: "Long-lever side plank"),
                    new("Hollow body hold", 2, 0, 15, RestSeconds: 60, TechniqueCue: "Extend your legs only as far as you can keep your back comfortable.", EasierAlternative: "Tuck hold", HarderAlternative: "One-leg-extended hollow hold"),
                    new("Bird dogs", 2, 8, Note: "per side", PerSide: true, RestSeconds: 45, TechniqueCue: "Reach long without rotating your hips.", EasierAlternative: "Arm-only or leg-only reaches", HarderAlternative: "Add a controlled pause")
                ],
                20,
                "Easy to moderate · RPE 4–6",
                "2–3 minutes of easy cat-cow movements and comfortable trunk rotations.",
                "Breathe slowly and finish with gentle, comfortable mobility.",
                "Add a few seconds to holds or one rep per side when movement stays controlled."),
            new(
                "Climbing support",
                "Shoulders & posture",
                "Light opposing-muscle and shoulder-control work to complement climbing.",
                [],
                [
                    new("Prone reverse snow angels", 2, 8, RestSeconds: 60, TechniqueCue: "Keep the movement small and shoulders relaxed away from your ears.", EasierAlternative: "Short-range prone arm lifts", HarderAlternative: "Add a 2-second pause"),
                    new("Scapular push-ups", 2, 10, RestSeconds: 60, TechniqueCue: "Keep elbows straight and move only your shoulder blades.", EasierAlternative: "Wall scapular push-ups", HarderAlternative: "Use a lower incline"),
                    new("Prone Y raises", 2, 8, RestSeconds: 60, TechniqueCue: "Use a small range and stop if you feel pinching.", EasierAlternative: "Wall Y slides", HarderAlternative: "Add a 2-second pause"),
                    new("Wrist extensor stretch", 2, 0, 20, Note: "per side, gentle", PerSide: true, RestSeconds: 30, TechniqueCue: "Use light pressure and stay in a comfortable range.", EasierAlternative: "Shorten the hold")
                ],
                20,
                "Easy · RPE 3–5",
                "Move shoulders and wrists gently for 3 minutes before starting.",
                "Keep mobility comfortable; skip movements that cause pain.",
                "Keep this session light and controlled; it is an accessory option, not a substitute for rest."),
            new(
                "Mobility reset",
                "Easy movement",
                "A low-effort alternative for a lighter day; keep every movement comfortable.",
                [],
                [
                    new("Cat-cow", 2, 8, RestSeconds: 30, TechniqueCue: "Move slowly with your breath; use a comfortable range.", EasierAlternative: "Smaller range"),
                    new("Thoracic rotations", 2, 8, Note: "per side", PerSide: true, RestSeconds: 30, TechniqueCue: "Rotate gently through your upper back without forcing the range.", EasierAlternative: "Smaller range"),
                    new("Hip flexor stretch", 2, 0, 20, Note: "per side, gentle", PerSide: true, RestSeconds: 30, TechniqueCue: "Keep ribs relaxed and stop at a mild stretch.", EasierAlternative: "Shorten the hold"),
                    new("Ankle rocks", 2, 8, Note: "per side", PerSide: true, RestSeconds: 30, TechniqueCue: "Keep your heel down and move only as far as comfortable.", EasierAlternative: "Use a smaller range")
                ],
                15,
                "Very easy · RPE 2–3",
                "Start gently; no separate warm-up is needed for this easy movement session.",
                "Finish with relaxed breathing and stop if anything feels painful.",
                "This is intentionally easy; there is no need to increase difficulty.")
        };

        if (selectedEquipment.Contains("pull-up-bar"))
        {
            recommendations.Add(new(
                "Pull & grip",
                "Back",
                "Controlled pulling practice; use a secure, correctly installed bar.",
                ["Pull-up bar"],
                [
                    new("Pull-up negatives", 3, 3, RestSeconds: 120, TechniqueCue: "Step to the top position and lower smoothly; avoid jumping into the bar.", EasierAlternative: "Band-assisted pull-ups", HarderAlternative: "Strict pull-ups"),
                    new("Active hangs", 3, 0, 15, RestSeconds: 90, TechniqueCue: "Use a comfortable grip and keep shoulders gently engaged.", EasierAlternative: "Feet-supported active hang", HarderAlternative: "Build hold time gradually"),
                    new("Hanging knee raises", 2, 8, RestSeconds: 90, TechniqueCue: "Move without swinging; bend knees as needed.", EasierAlternative: "Lying knee raises", HarderAlternative: "Hanging leg raises")
                ],
                25,
                "Moderate · RPE 5–7",
                "Warm shoulders and wrists, then do a few easy feet-supported hangs.",
                "Step down carefully and relax your hands and shoulders.",
                "Use a stable step for negatives and progress only while each lowering stays controlled."));
        }

        if (selectedEquipment.Contains("gymnastic-rings"))
        {
            recommendations.Add(new(
                "Rings: pull & stability",
                "Back and control",
                "Adjust ring height and body angle; secure the rings before use.",
                ["Gymnastic rings"],
                [
                    new("Ring rows", 3, 8, RestSeconds: 90, TechniqueCue: "Keep your body in one line and pull rings toward your lower ribs.", EasierAlternative: "Stand more upright", HarderAlternative: "Walk feet farther forward"),
                    new("Ring support hold", 3, 0, 10, RestSeconds: 90, TechniqueCue: "Keep rings close and shoulders comfortable; use foot support if needed.", EasierAlternative: "Feet-assisted support", HarderAlternative: "Build hold time gradually"),
                    new("Ring push-ups", 2, 6, RestSeconds: 90, TechniqueCue: "Keep rings steady and stop before form breaks.", EasierAlternative: "Incline ring push-ups", HarderAlternative: "Lower the rings slightly")
                ],
                25,
                "Moderate · RPE 5–7",
                "Check anchors and ring height, then warm shoulders with easy arm circles.",
                "Finish with easy shoulder and wrist mobility.",
                "Change body angle or ring height in small steps; prioritize steady rings over more reps."));
        }

        if (selectedEquipment.Contains("resistance-bands"))
        {
            recommendations.Add(new(
                "Bands: pull & posture",
                "Back and shoulders",
                "Inspect bands for damage and anchor them securely.",
                ["Resistance bands"],
                [
                    new("Band rows", 3, 12, RestSeconds: 60, TechniqueCue: "Keep shoulders down and pause briefly as elbows pass your sides.", EasierAlternative: "Use a lighter band", HarderAlternative: "Use a slightly stronger band"),
                    new("Band pull-aparts", 2, 12, RestSeconds: 45, TechniqueCue: "Keep ribs relaxed and hands within a comfortable range.", EasierAlternative: "Use a lighter band", HarderAlternative: "Add a brief pause"),
                    new("Band-assisted pull-ups", 3, 5, RestSeconds: 120, TechniqueCue: "Secure the band as intended by its maker and move without bouncing.", EasierAlternative: "Band rows", HarderAlternative: "Use less assistance")
                ],
                25,
                "Moderate · RPE 5–7",
                "Check the band and anchor, then do easy shoulder circles and light rows.",
                "Release band tension before moving away from the anchor.",
                "Add reps first, then use a slightly stronger band if control stays consistent."));
        }

        if (selectedEquipment.Contains("dip-bars"))
        {
            recommendations.Add(new(
                "Dip strength",
                "Push",
                "Practice supported pushing on stable bars; use a comfortable range and avoid forced depth.",
                ["Dip bars"],
                [
                    new("Assisted dips", 3, 5, RestSeconds: 120, TechniqueCue: "Use your feet for assistance and stop before shoulders feel strained.", EasierAlternative: "Feet-supported shallow dips", HarderAlternative: "Add reps gradually"),
                    new("Straight-arm support hold", 3, 0, 15, RestSeconds: 90, TechniqueCue: "Keep elbows comfortable and shoulders away from your ears.", EasierAlternative: "Feet-supported support hold", HarderAlternative: "Build hold time gradually"),
                    new("Scapular push-ups", 2, 10, RestSeconds: 60, TechniqueCue: "Keep elbows straight and let shoulder blades glide smoothly.", EasierAlternative: "Wall scapular push-ups", HarderAlternative: "Use a lower incline")
                ],
                25,
                "Moderate · RPE 5–7",
                "Check bars for stability, then warm wrists and shoulders gently.",
                "Step down safely and use comfortable shoulder mobility.",
                "Keep dips shallow until control is comfortable; increase range or reps gradually, not both."));
        }

        if (selectedEquipment.Contains("parallettes"))
        {
            recommendations.Add(new(
                "Parallettes: core & compression",
                "Skill practice",
                "Practice supported holds and compression in short, controlled sets on stable parallettes.",
                ["Parallettes"],
                [
                    new("Tuck L-sit hold", 4, 0, 8, RestSeconds: 90, TechniqueCue: "Press the bars down and use a tuck that lets you breathe.", EasierAlternative: "Feet-supported tuck hold", HarderAlternative: "Extend one leg at a time"),
                    new("Pike push-ups", 3, 6, RestSeconds: 90, TechniqueCue: "Keep hips high and use a controlled range.", EasierAlternative: "Hands-elevated pike push-ups", HarderAlternative: "Feet-elevated pike push-ups"),
                    new("Seated knee lifts", 3, 8, RestSeconds: 60, TechniqueCue: "Sit tall and lift knees without rocking.", EasierAlternative: "Single-knee lifts", HarderAlternative: "Straight-leg lifts")
                ],
                25,
                "Moderate · RPE 5–7",
                "Check the bars are stable; warm wrists and shoulders with easy movements.",
                "Step off safely and finish with gentle wrist movement.",
                "Build hold time a few seconds at a time before extending your legs."));
        }

        if (selectedEquipment.Contains("dumbbells"))
        {
            recommendations.Add(new(
                "Dumbbells: full body",
                "Full body",
                "Choose a load that allows steady repetitions with a few comfortable reps in reserve.",
                ["Dumbbells"],
                [
                    new("Goblet squats", 3, 10, RestSeconds: 90, TechniqueCue: "Hold the weight close and use a comfortable depth.", EasierAlternative: "Bodyweight squats", HarderAlternative: "Add a small amount of load"),
                    new("Single-arm rows", 3, 10, Note: "per side", PerSide: true, RestSeconds: 75, TechniqueCue: "Support your free hand and keep your trunk steady.", EasierAlternative: "Use a lighter dumbbell", HarderAlternative: "Pause at the top"),
                    new("Dumbbell floor press", 3, 10, RestSeconds: 90, TechniqueCue: "Keep wrists stacked and lower with control.", EasierAlternative: "Use a lighter dumbbell", HarderAlternative: "Add a small amount of load"),
                    new("Dumbbell Romanian deadlift", 2, 10, RestSeconds: 90, TechniqueCue: "Hinge at the hips and keep weights close to your legs.", EasierAlternative: "Unloaded hip hinges", HarderAlternative: "Add a small amount of load")
                ],
                30,
                "Moderate · RPE 5–7",
                "Start with easy unloaded squats and hip hinges, then a light practice set.",
                "Set weights down securely and walk easily for a few minutes.",
                "Increase load only when all reps remain smooth and controlled."));
        }

        if (selectedEquipment.Contains("bench-chair"))
        {
            recommendations.Add(new(
                "Bench or chair: legs & push",
                "Lower body",
                "Use a sturdy, non-slip surface placed against a wall; step down carefully.",
                ["Bench or sturdy chair"],
                [
                    new("Rear-foot elevated split squats", 2, 6, Note: "per side", PerSide: true, RestSeconds: 90, TechniqueCue: "Use a low surface and hold support if balance is uncertain.", EasierAlternative: "Supported split squats", HarderAlternative: "Add reps gradually"),
                    new("Step-ups", 2, 8, Note: "per side", PerSide: true, RestSeconds: 75, TechniqueCue: "Use a low, stable step and control the step down.", EasierAlternative: "Supported low step-ups", HarderAlternative: "Use a slightly higher stable step"),
                    new("Incline push-ups", 3, 8, RestSeconds: 60, TechniqueCue: "Choose a stable surface and keep your body in one line.", EasierAlternative: "Wall push-ups", HarderAlternative: "Use a lower incline")
                ],
                25,
                "Moderate · RPE 5–7",
                "Check the surface is stable, then warm up with easy squats and shoulder circles.",
                "Step down safely and walk easily for a few minutes.",
                "Lower the surface or add reps in small steps while maintaining control."));
        }

        var trainingHistory = history?.ToList() ?? [];
        var asOf = today?.Date ?? DateTime.Today;
        return recommendations
            .Select(recommendation => ExerciseProgressionAdvisor.Personalize(recommendation, trainingHistory, asOf))
            .ToList();
    }
}
