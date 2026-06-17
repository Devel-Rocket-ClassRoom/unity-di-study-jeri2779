using System;

namespace DIStudy.WhackAMole
{
    public interface IHighScoreService
    {
        int HighScore { get; }

        event Action<int> HighScoreChanged;

        int Load();

        bool TrySave(int score);
    }
}
