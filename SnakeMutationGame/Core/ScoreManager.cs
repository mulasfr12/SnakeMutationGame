namespace SnakeMutationGame.Core
{
    public class ScoreManager
    {
        public int Score { get; private set; }
        public int HighScore { get; private set; }

        public void AddPoints(int points) => Score += points;

        // Call when the game ends so the high score is updated before showing the screen.
        public void RegisterGameOver()
        {
            if (Score > HighScore)
                HighScore = Score;
        }

        public void Reset() => Score = 0;
    }
}
