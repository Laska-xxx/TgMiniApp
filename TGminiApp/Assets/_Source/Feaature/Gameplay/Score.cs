using System;

namespace Feaature.Gameplay.Data
{
    public class Score
    {
        public int CurrentValue { get; private set; }

        public event Action<int> OnScoreChanged;

        public void LoadScore(int loadedScore)
        {
            CurrentValue = loadedScore;
            OnScoreChanged?.Invoke(CurrentValue);
        }

        public void AddPoints(int points)
        {
            CurrentValue += points;
            OnScoreChanged?.Invoke(CurrentValue);
        }
    }
}