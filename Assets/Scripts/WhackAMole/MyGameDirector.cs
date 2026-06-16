using System;
using UnityEngine;
using VContainer.Unity;

namespace DIStudy.WhackAMole.Student
{
    public sealed class MyGameDirector : IStartable, ITickable, IDisposable, IGameStateService
    {
        private readonly IScoreService m_Score;
        private readonly ISaveService m_Save;
        private readonly MyGameConfig m_Config;

        private float m_RemainTime;
        private bool m_GameOverFired;

        public float TimeRemaining => m_RemainTime;
        public bool IsPlaying => m_RemainTime > 0f;

        public event Action OnGameOver;
        public event Action OnGameRestart;

        public MyGameDirector(IScoreService score, ISaveService save, MyGameConfig config)
        {
            m_Score = score;
            m_Save = save;
            m_Config = config;
            m_RemainTime = config.GameDuration;
        }

        public void Start()
        {
            m_Score.Restore(0);
        }

        public void Tick()
        {
            if (!IsPlaying)
                return;

            m_RemainTime -= Time.deltaTime;

            if (m_RemainTime <= 0f && !m_GameOverFired)
            {
                m_RemainTime = 0f;
                m_GameOverFired = true;

                int best = m_Save.LoadBestScore();
                if (m_Score.CurrentScore > best)
                    m_Save.SaveBestScore(m_Score.CurrentScore);

                m_Save.SaveScore(m_Score.CurrentScore);
                OnGameOver?.Invoke();
            }
        }

        public void Restart()
        {
            m_RemainTime = m_Config.GameDuration;
            m_GameOverFired = false;
            m_Score.Restore(0);
            OnGameRestart?.Invoke();
        }

        public void Dispose()
        {
            m_Save.SaveScore(m_Score.CurrentScore);
        }
    }
}
