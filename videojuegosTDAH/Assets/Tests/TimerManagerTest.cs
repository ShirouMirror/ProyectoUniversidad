using NUnit.Framework;

public class TimerManagerTest
{
    [Test]
    public void DecreaseTime_ReducesTime()
    {
        TimerManager timer = new TimerManager(30);

        timer.DecreaseTime(10);

        Assert.AreEqual(20, timer.timeRemaining);
    }

    [Test]
    public void TimeCannotBeNegative()
    {
        TimerManager timer = new TimerManager(5);

        timer.DecreaseTime(10);

        Assert.AreEqual(0, timer.timeRemaining);
    }

    [Test]
    public void IsTimeOver_ReturnsTrue()
    {
        TimerManager timer = new TimerManager(0);

        bool result = timer.IsTimeOver();

        Assert.IsTrue(result);
    }
}