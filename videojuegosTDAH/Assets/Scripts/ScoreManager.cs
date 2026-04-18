public class ScoreManager
{
    public int score = 0;

    public void AddPoints(int points)
    {
        score += points;
    }
    public void RemovePoints(int points)
    {
        score -= points;
    }

    public void ResetScore()
    {
        score = 0;
    }
}
