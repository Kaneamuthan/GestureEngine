using UnityEngine;

namespace GestureEngine
{
    public class ZoomController : MonoBehaviour
    {
        public static ZoomController Instance { get; private set; }

        [Header("Target")]
        [SerializeField] private Camera targetCamera;

        [Header("Zoom Settings")]
        [SerializeField] private float zoomSpeed = 20f;
        [SerializeField] private float easeSpeed = 6f;
        [SerializeField] private float minFOV = 10f;
        [SerializeField] private float maxFOV = 80f;

        [Header("Voice Zoom")]
        [SerializeField] private float voiceZoomSpeed = 25f;

        private float _targetFOV;
        private bool _initialized = false;

        private bool _voiceZoomIn = false;
        private bool _voiceZoomOut = false;

        private float _voiceZoomEndTime = -1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            if (targetCamera == null)
            {
                Debug.LogError(
                    "ZoomController: No camera assigned and no Camera.main found."
                );

                enabled = false;
                return;
            }

            _targetFOV = targetCamera.fieldOfView;
            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized || targetCamera == null)
            {
                return;
            }

            // ========================================================
            // EXISTING MEDIAPIPE HAND ZOOM
            // ========================================================

            if (GestureModeResolver.Instance != null)
            {
                ZoomState zoom =
                    GestureModeResolver.Instance.LeftZoom;

                if (zoom == ZoomState.In)
                {
                    _targetFOV -=
                        zoomSpeed * Time.deltaTime;
                }
                else if (zoom == ZoomState.Out)
                {
                    _targetFOV +=
                        zoomSpeed * Time.deltaTime;
                }
            }

            // ========================================================
            // VOICE ZOOM
            // ========================================================

            if (Time.unscaledTime < _voiceZoomEndTime)
            {
                if (_voiceZoomIn)
                {
                    _targetFOV -=
                        voiceZoomSpeed *
                        Time.deltaTime;
                }

                if (_voiceZoomOut)
                {
                    _targetFOV +=
                        voiceZoomSpeed *
                        Time.deltaTime;
                }
            }
            else
            {
                _voiceZoomIn = false;
                _voiceZoomOut = false;
            }

            _targetFOV =
                Mathf.Clamp(
                    _targetFOV,
                    minFOV,
                    maxFOV
                );

            targetCamera.fieldOfView =
                Mathf.Lerp(
                    targetCamera.fieldOfView,
                    _targetFOV,
                    Time.deltaTime * easeSpeed
                );
        }

        // ============================================================
        // VOICE API
        // ============================================================

        public void VoiceZoomIn(float duration = 1.5f)
        {
            if (!_initialized)
            {
                Debug.LogWarning(
                    "VOICE: ZoomController is not initialized."
                );

                return;
            }

            _voiceZoomIn = true;
            _voiceZoomOut = false;

            _voiceZoomEndTime =
                Time.unscaledTime +
                Mathf.Max(0.1f, duration);

            Debug.Log(
                "VOICE: Zoom In activated."
            );
        }

        public void VoiceZoomOut(float duration = 1.5f)
        {
            if (!_initialized)
            {
                Debug.LogWarning(
                    "VOICE: ZoomController is not initialized."
                );

                return;
            }

            _voiceZoomIn = false;
            _voiceZoomOut = true;

            _voiceZoomEndTime =
                Time.unscaledTime +
                Mathf.Max(0.1f, duration);

            Debug.Log(
                "VOICE: Zoom Out activated."
            );
        }

        public void ResetZoom()
        {
            if (!_initialized || targetCamera == null)
            {
                return;
            }

            _targetFOV =
                Mathf.Clamp(
                    targetCamera.fieldOfView,
                    minFOV,
                    maxFOV
                );

            _voiceZoomIn = false;
            _voiceZoomOut = false;
            _voiceZoomEndTime = -1f;
        }
    }
}