using System;

namespace DIStudy.WhackAMole.Student
{
    public interface ISaveService
    {
        event Action<int> Saved;

        int LoadScore();
        void SaveScore(int score);

        int LoadBestScore();
        void SaveBestScore(int score);
    }
}
