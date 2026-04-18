public class RewardSystem
{
    public int stars = 0;

    public void AddStar()
    {
        stars++;
    }

    public bool HasEnoughStars(int required)
    {
        return stars >= required;
    }

    public void ResetStars()
    {
        stars = 0;
    }
}