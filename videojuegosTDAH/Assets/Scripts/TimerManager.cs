public class TimerManager
{
    public float timeRemaining;

    public TimerManager(float startTime)
    {
        timeRemaining = startTime;
    }

    public void DecreaseTime(float amount)
    {
        timeRemaining -= amount;

        if (timeRemaining < 0)
        {
            timeRemaining = 0;
        }
    }

    public bool IsTimeOver()
    {
        return timeRemaining <= 0;
    }
}