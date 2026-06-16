using UnityEngine;
using VContainer;
using VContainer.Unity;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace DIStudy.WhackAMole.Student
{
    public class MoleSpawner : IStartable, IMoleEventHandler
    {
        private static readonly float[] SpawnPoints = { -2f, 0f, 2f };
        private static readonly float RiseDuration = 0.4f;

        private readonly IObjectResolver m_Resolver;
        private readonly MyGameConfig m_Config;
        private readonly IGameStateService m_GameState;
        private readonly HashSet<Vector3> m_UsedPositions = new HashSet<Vector3>();
        private readonly List<Mole> m_ActiveMoles = new List<Mole>();

        private int m_SpawnQueue = 0;

        public MoleSpawner(IObjectResolver resolver, MyGameConfig config, IGameStateService gameState)
        {
            m_Resolver = resolver;
            m_Config = config;
            m_GameState = gameState;

            m_GameState.OnGameOver += OnGameOver;
            m_GameState.OnGameRestart += OnGameRestart;
        }

        public void Start()
        {
            m_SpawnQueue = m_Config.MoleCount;
            SpawnLoop().Forget();
        }

        private async UniTaskVoid SpawnLoop()
        {
            while (true)
            {
                if (m_GameState.IsPlaying && m_SpawnQueue > 0)
                {
                    m_SpawnQueue--;
                    Spawn();
                    await UniTask.WaitForSeconds(RiseDuration);
                }
                await UniTask.Yield();
            }
        }

        private void Spawn()
        {
            Vector3? position = GetAvailablePosition();
            if (position == null)
            {
                m_SpawnQueue++;
                return;
            }

            m_UsedPositions.Add(position.Value);

            Mole mole = m_Resolver.Instantiate(m_Config.MolePrefab, position.Value, m_Config.MolePrefab.transform.rotation);
            m_ActiveMoles.Add(mole);
            mole.Rise(position.Value).Forget();
            mole.Hide().Forget();
        }

        private Vector3? GetAvailablePosition()
        {
            List<Vector3> available = new List<Vector3>();
            foreach (float x in SpawnPoints)
                foreach (float z in SpawnPoints)
                {
                    Vector3 pos = new Vector3(x, 0.5f, z);
                    if (!m_UsedPositions.Contains(pos))
                        available.Add(pos);
                }

            if (available.Count == 0)
                return null;

            return available[Random.Range(0, available.Count)];
        }

        private void OnGameOver()
        {
            foreach (Mole mole in m_ActiveMoles)
                if (mole != null)
                    Object.Destroy(mole.gameObject);

            m_ActiveMoles.Clear();
            m_UsedPositions.Clear();
            m_SpawnQueue = 0;
        }

        private void OnGameRestart()
        {
            m_SpawnQueue = m_Config.MoleCount;
        }

        public void OnMoleHit(Mole mole)
        {
            m_ActiveMoles.Remove(mole);
            m_UsedPositions.Remove(mole.HolePosition);
            EnqueueAfterDelay().Forget();
        }

        public void OnMoleHidden(Mole mole)
        {
            m_ActiveMoles.Remove(mole);
            m_UsedPositions.Remove(mole.HolePosition);
            EnqueueAfterDelay().Forget();
        }

        private async UniTaskVoid EnqueueAfterDelay()
        {
            await UniTask.WaitForSeconds(m_Config.RespawnDelay);
            if (m_GameState.IsPlaying)
                m_SpawnQueue++;
        }
    }
}
