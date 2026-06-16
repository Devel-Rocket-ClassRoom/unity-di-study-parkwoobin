using System;

namespace DIStudy.WhackAMole.Student
{
    public interface IGameStateService
    {
        bool IsPlaying { get; }
        event Action OnGameOver;
        event Action OnGameRestart;
        void Restart();
    }
}
