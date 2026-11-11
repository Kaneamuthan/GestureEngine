using UnityEngine;

namespace GestureEngine
{
    public class AudioFeedbackManager : MonoBehaviour
    {
        public static AudioFeedbackManager Instance { get; private set; }

        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip grabClip;
        [SerializeField] private AudioClip explodeWhooshClip;
        [SerializeField] private AudioClip resetSnapClip;
        [SerializeField] private AudioClip restoreClip;
        [SerializeField] private AudioClip manualToggleClip;

        private GestureMode _lastMode = GestureMode.None;
        private float _lastWhooshTime = -10f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        }

        private void Update()
        {
            if (GestureModeResolver.Instance == null) return;

            var mode = GestureModeResolver.Instance.CurrentMode;

            if (mode != _lastMode)
            {
                if (mode == GestureMode.ExplodeControl) PlayWhoosh();
                else if (mode == GestureMode.Reset) Play(resetSnapClip);
                else if (mode == GestureMode.Restore) Play(restoreClip);
                else if (mode == GestureMode.PartGrab) Play(grabClip);
            }

            _lastMode = mode;
        }

        private void Play(AudioClip clip)
        {
            if (clip == null || audioSource == null) return;
            audioSource.PlayOneShot(clip);
        }

        private void PlayWhoosh()
        {
            if (Time.time - _lastWhooshTime > 1.5f)
            {
                Play(explodeWhooshClip);
                _lastWhooshTime = Time.time;
            }
        }

        public void PlayManualToggle()
        {
            Play(manualToggleClip);
        }
    }
}