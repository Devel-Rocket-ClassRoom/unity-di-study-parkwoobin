using System;
using UnityEngine;

namespace DIStudy.WhackAMole.Student
{
    public sealed class MyPlayerPrefsSaveService : ISaveService
    {
        private const string ScoreKey = "DIStudy.WhackAMole.Score";
        private const string BestScoreKey = "DIStudy.WhackAMole.BestScore";

        public event Action<int> Saved;

        public int LoadScore() => PlayerPrefs.GetInt(ScoreKey, 0);

        public void SaveScore(int score)
        {
            PlayerPrefs.SetInt(ScoreKey, score);
            PlayerPrefs.Save();
            Saved?.Invoke(score);
        }

        public int LoadBestScore() => PlayerPrefs.GetInt(BestScoreKey, 0);

        public void SaveBestScore(int score)
        {
            PlayerPrefs.SetInt(BestScoreKey, score);
            PlayerPrefs.Save();
        }
    }
}
