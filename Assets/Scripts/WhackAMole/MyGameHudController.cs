using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace DIStudy.WhackAMole.Student
{
    public class MyGameHudController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_ScoreText;
        [SerializeField] private TextMeshProUGUI m_RemainTimeText;
        [SerializeField] private TextMeshProUGUI m_BestScoreText;
        [SerializeField] private TextMeshProUGUI m_StatusText;
        [SerializeField] private Button m_ResetButton;

        private IScoreService m_Score;
        private ISaveService m_Save;
        private MyGameDirector m_Director;

        [Inject]
        public void Construct(IScoreService score, ISaveService save, MyGameDirector director)
        {
            m_Score = score;
            m_Save = save;
            m_Director = director;
        }

        private void Start()
        {
            if (m_Score == null)
            {
                SetStatus("<color=#ff5555>주입 실패</color>");
                return;
            }

            m_Score.ScoreChanged += OnScoreChanged;
            m_Director.OnGameOver += OnGameOver;
            m_Director.OnGameRestart += OnGameRestart;

            if (m_ResetButton != null)
                m_ResetButton.onClick.AddListener(OnResetClicked);

            OnScoreChanged(m_Score.CurrentScore);
            UpdateBestScore();
            SetStatus("게임 시작!");
        }

        private void Update()
        {
            if (m_RemainTimeText != null && m_Director != null)
                m_RemainTimeText.text = $"남은 시간: {m_Director.TimeRemaining:F1}초";
        }

        private void OnDestroy()
        {
            if (m_Score != null) m_Score.ScoreChanged -= OnScoreChanged;
            if (m_Director != null)
            {
                m_Director.OnGameOver -= OnGameOver;
                m_Director.OnGameRestart -= OnGameRestart;
            }
        }

        private void OnScoreChanged(int score)
        {
            if (m_ScoreText != null)
                m_ScoreText.text = $"점수: {score}";
        }

        private void OnGameOver()
        {
            UpdateBestScore();
            SetStatus("게임 종료! 다시 시작하려면 버튼을 누르세요.");
        }

        private void OnGameRestart()
        {
            SetStatus("게임 시작!");
        }

        private void OnResetClicked()
        {
            m_Director.Restart();
        }

        private void UpdateBestScore()
        {
            if (m_BestScoreText != null)
                m_BestScoreText.text = $"최고 기록: {m_Save.LoadBestScore()}";
        }

        private void SetStatus(string message)
        {
            if (m_StatusText != null)
                m_StatusText.text = message;
        }
    }
}
