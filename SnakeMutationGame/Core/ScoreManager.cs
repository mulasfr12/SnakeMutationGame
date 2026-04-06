using System;
using System.IO;

namespace SnakeMutationGame.Core
{
    public class ScoreManager
    {
        private static readonly string SavePath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SnakeMutationGame",
                "highscore.dat");

        public int   Score        { get; private set; }
        public int   HighScore    { get; private set; }
        public float SurvivalTime { get; private set; }  // seconds alive this run
        public bool  IsNewHighScore { get; private set; }

        public ScoreManager()
        {
            HighScore = LoadHighScore();
        }

        public void AddPoints(int points) => Score += points;

        public void UpdateSurvivalTime(float dt) => SurvivalTime += dt;

        // Call when the game ends.
        public void RegisterGameOver()
        {
            IsNewHighScore = Score > HighScore;
            if (IsNewHighScore)
            {
                HighScore = Score;
                SaveHighScore(HighScore);
            }
        }

        public void Reset()
        {
            Score          = 0;
            SurvivalTime   = 0f;
            IsNewHighScore = false;
        }

        // -----------------------------------------------------------------------
        // Persistence
        // -----------------------------------------------------------------------
        private static int LoadHighScore()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string text = File.ReadAllText(SavePath).Trim();
                    if (int.TryParse(text, out int v)) return Math.Max(0, v);
                }
            }
            catch { /* first run or corrupted file — treat as zero */ }
            return 0;
        }

        private static void SaveHighScore(int score)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
                File.WriteAllText(SavePath, score.ToString());
            }
            catch { /* best-effort — if the write fails the game still runs */ }
        }
    }
}
