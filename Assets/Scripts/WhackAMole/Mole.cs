using UnityEngine;
using VContainer;
using Cysharp.Threading.Tasks;

namespace DIStudy.WhackAMole.Student
{
    public class Mole : MonoBehaviour
    {
        [SerializeField]
        private AudioClip m_CollectClip;

        private IScoreService m_Score;
        private IAudioService m_Audio;
        private MyGameConfig m_Config;
        private IMoleEventHandler m_Handler;
        private bool m_Hit;

        public Vector3 HolePosition { get; private set; }

        [Inject]
        public void Construct(IScoreService score, IAudioService audio, MyGameConfig config, IMoleEventHandler handler)
        {
            m_Score = score;
            m_Audio = audio;
            m_Config = config;
            m_Handler = handler;
        }

        public void Hit()
        {
            if (m_Hit)
                return;

            if (m_Score == null)
            {
                Debug.LogWarning("[Mole] 주입되지 않았습니다 — IObjectResolver.Instantiate로 생성했는지 확인하세요.");
                return;
            }

            m_Hit = true;
            m_Score.Add(m_Config.MoleValue);
            m_Audio.PlaySoundEffect(m_CollectClip);
            m_Handler.OnMoleHit(this);
            Destroy(gameObject);
        }

        public async UniTaskVoid Rise(Vector3 holePosition)
        {
            HolePosition = holePosition;
            transform.position = holePosition + Vector3.down * 1.5f;

            float elapsed = 0f;
            float duration = 0.4f;
            Vector3 start = transform.position;

            var token = this.GetCancellationTokenOnDestroy();

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(start, holePosition, elapsed / duration);
                await UniTask.Yield(token);
            }

            transform.position = holePosition;
        }

        public async UniTaskVoid Hide()
        {
            var token = this.GetCancellationTokenOnDestroy();
            await UniTask.WaitForSeconds(m_Config.DisappearDelay, cancellationToken: token);

            Vector3 start = transform.position;
            Vector3 end = start + Vector3.down * 1.5f;

            float elapsed = 0f;
            float duration = 0.4f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(start, end, elapsed / duration);
                await UniTask.Yield(token);
            }

            transform.position = end;
            if (!m_Hit)
                m_Handler.OnMoleHidden(this);
            Destroy(gameObject);
        }
    }
}
