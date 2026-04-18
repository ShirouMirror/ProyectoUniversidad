using NUnit.Framework;

public class RewardSystemTest
{
    [Test]
    public void AddStar_IncreasesStars()
    {
        RewardSystem reward = new RewardSystem();

        reward.AddStar();

        Assert.AreEqual(1, reward.stars);
    }

    [Test]
    public void HasEnoughStars_ReturnsTrue()
    {
        RewardSystem reward = new RewardSystem();
        reward.stars = 5;

        bool result = reward.HasEnoughStars(3);

        Assert.IsTrue(result);
    }

    [Test]
    public void ResetStars_SetsStarsToZero()
    {
        RewardSystem reward = new RewardSystem();
        reward.stars = 10;

        reward.ResetStars();

        Assert.AreEqual(0, reward.stars);
    }
}