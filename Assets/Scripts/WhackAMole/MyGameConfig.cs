using System;
using UnityEngine;

namespace DIStudy.WhackAMole.Student
{
    [Serializable]
    public class MyGameConfig
    {
        [SerializeField]
        private Mole m_MolePrefab;

        [SerializeField]
        private int m_MoleValue = 1;

        [SerializeField]
        private float m_AutoSaveInterval = 10f;

        [SerializeField]
        private int m_MoleCount = 3;

        [SerializeField]
        private float m_RespawnDelay = 0.5f;

        [SerializeField]
        private float m_DisappearDelay = 2f;

        [SerializeField]
        private float m_GameDuration = 30f;

        public Mole MolePrefab => m_MolePrefab;
        public int MoleValue => m_MoleValue;
        public float AutoSaveInterval => m_AutoSaveInterval;
        public int MoleCount => m_MoleCount;
        public float RespawnDelay => m_RespawnDelay;
        public float DisappearDelay => m_DisappearDelay;
        public float GameDuration => m_GameDuration;
    }
}
