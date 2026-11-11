using UnityEngine;

namespace GestureEngine
{
    public class UserManualController : MonoBehaviour
    {
        public static UserManualController Instance { get; private set; }

        [Header("GESTURE SETTINGS")]
        [SerializeField] private bool invertHandednessLabels = true;

        [Header("MANUAL")]
        [SerializeField] private bool startOpen = false;

        public bool IsManualOpen { get; private set; }

        private bool _pinchActive;
        private bool _toggleFiredThisPinch;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            IsManualOpen = startOpen;

            Debug.Log(
                "USER MANUAL CONTROLLER: READY"
            );
        }

        private void Update()
        {
            HandleGestureToggle();
        }

        // =========================================================
        // GESTURE MANUAL TOGGLE
        // =========================================================

        private void HandleGestureToggle()
        {
            if (HandTrackingBridge.Instance == null)
                return;

            bool leftPinkyPinchNow = false;

            foreach (var hand in HandTrackingBridge.Instance.Hands)
            {
                if (!hand.isTracked)
                    continue;

                string effectiveHand =
                    GetEffectiveHandedness(hand.handedness);

                if (effectiveHand == "Left" &&
                    hand.isThumbPinkyPinch)
                {
                    leftPinkyPinchNow = true;
                    break;
                }
            }

            if (leftPinkyPinchNow && !_pinchActive)
            {
                _pinchActive = true;

                if (!_toggleFiredThisPinch)
                {
                    ToggleManual();

                    _toggleFiredThisPinch = true;
                }
            }
            else if (!leftPinkyPinchNow && _pinchActive)
            {
                _pinchActive = false;
                _toggleFiredThisPinch = false;
            }
        }

        // =========================================================
        // HANDEDNESS
        // =========================================================

        private string GetEffectiveHandedness(string rawLabel)
        {
            if (!invertHandednessLabels)
                return rawLabel;

            if (rawLabel == "Left")
                return "Right";

            if (rawLabel == "Right")
                return "Left";

            return rawLabel;
        }

        // =========================================================
        // OPEN
        // =========================================================

        public void OpenManual()
        {
            IsManualOpen = true;

            Debug.Log(
                "USER MANUAL: OPENED"
            );

            if (AudioFeedbackManager.Instance != null)
            {
                AudioFeedbackManager.Instance.PlayManualToggle();
            }
        }

        // =========================================================
        // CLOSE
        // =========================================================

        public void CloseManual()
        {
            IsManualOpen = false;

            Debug.Log(
                "USER MANUAL: CLOSED"
            );

            if (AudioFeedbackManager.Instance != null)
            {
                AudioFeedbackManager.Instance.PlayManualToggle();
            }
        }

        // =========================================================
        // TOGGLE
        // =========================================================

        public void ToggleManual()
        {
            if (IsManualOpen)
            {
                CloseManual();
            }
            else
            {
                OpenManual();
            }
        }

        // =========================================================
        // VOICE / UI TEST METHODS
        // =========================================================

        public void VoiceShowManual()
        {
            Debug.Log(
                "USER MANUAL: VoiceShowManual() called"
            );

            OpenManual();
        }

        public void VoiceHideManual()
        {
            Debug.Log(
                "USER MANUAL: VoiceHideManual() called"
            );

            CloseManual();
        }
    }
}