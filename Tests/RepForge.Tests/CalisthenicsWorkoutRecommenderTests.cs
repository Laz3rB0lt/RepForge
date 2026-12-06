using RepForge.Data;
using RepForge.Services;

namespace RepForge.Tests;

public sealed class CalisthenicsWorkoutRecommenderTests
{
    [Fact]
    public void NoEquipmentProfileGetsSeveralDistinctWorkoutOptions()
    {
        var recommendations = CalisthenicsWorkoutRecommender.Recommend(new UserProfile());

        Assert.True(recommendations.Count >= 4);
        Assert.Contains(recommendations, item => item.Name == "Mobility reset");
        Assert.Contains(recommendations, item => item.Name == "Climbing support");
    }

    [Fact]
    public void MultipleEquipmentSelectionsProduceEachMatchingAlternative()
    {
        var profile = new UserProfile
        {
            Equipment = ["pull-up-bar", "gymnastic-rings", "resistance-bands"]
        };

        var recommendations = CalisthenicsWorkoutRecommender.Recommend(profile);

        Assert.Contains(recommendations, item => item.Name == "Pull & grip");
        Assert.Contains(recommendations, item => item.Name == "Rings: pull & stability");
        Assert.Contains(recommendations, item => item.Name == "Bands: pull & posture");
    }

    [Fact]
    public void RecommendationsIncludeGuidanceRestAndExerciseAlternatives()
    {
        var equipment = EquipmentCatalog.Options.Select(option => option.Id).ToList();
        var recommendations = CalisthenicsWorkoutRecommender.Recommend(new UserProfile { Equipment = equipment });

        Assert.All(recommendations, recommendation =>
        {
            Assert.True(recommendation.DurationMinutes > 0);
            Assert.False(string.IsNullOrWhiteSpace(recommendation.Effort));
            Assert.False(string.IsNullOrWhiteSpace(recommendation.WarmUp));
            Assert.False(string.IsNullOrWhiteSpace(recommendation.CoolDown));
            Assert.False(string.IsNullOrWhiteSpace(recommendation.Progression));
            Assert.NotEmpty(recommendation.Exercises);
            Assert.All(recommendation.Exercises, exercise =>
            {
                Assert.InRange(exercise.RestSeconds, 1, 600);
                Assert.False(string.IsNullOrWhiteSpace(exercise.TechniqueCue));
                Assert.True(
                    !string.IsNullOrWhiteSpace(exercise.EasierAlternative)
                    || !string.IsNullOrWhiteSpace(exercise.HarderAlternative));
            });
        });
    }
}
