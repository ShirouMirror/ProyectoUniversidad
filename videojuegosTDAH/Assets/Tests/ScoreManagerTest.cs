using NUnit.Framework;

public class ScoreManagerTest
{
    [Test]
    public void AddPoints_IncreasesScore()
    {
        ScoreManager manager = new ScoreManager();

        manager.AddPoints(10);

        Assert.AreEqual(10, manager.score);
    }

    [Test]
    public void RemovePoints_DecreasesScore()
    {
        ScoreManager manager = new ScoreManager();
        manager.score = 20;

        manager.RemovePoints(5);

        Assert.AreEqual(15, manager.score);
    }

    [Test]
    public void ResetScore_SetsScoreToZero()
    {
        ScoreManager manager = new ScoreManager();
        manager.score = 50;

        manager.ResetScore();

        Assert.AreEqual(0, manager.score);
    }
}