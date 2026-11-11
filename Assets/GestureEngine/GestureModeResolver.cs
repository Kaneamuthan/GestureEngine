using UnityEngine;

namespace GestureEngine
{
    public enum GestureMode
    {
        None,
        ExplodeControl,
        Freeze,
        Reset,
        Restore,
        ZoomOut,
        ZoomIn,
        PartGrab,
        Rotate
    }

    public enum RightHandAction
    {
        None,
        Grab,
        Rotate,
        Freeze,
        Reset,
        Restore
    }

    public enum ZoomState
    {
        None,
        In,
        Out
    }

    public class GestureModeResolver : MonoBehaviour
    {
        public static GestureModeResolver Instance { get; private set; }

        [Header("Explode Sensitivity")]
        [SerializeField]
        private float movementEpsilon = 0.002f;

        [Header("Handedness")]
        [SerializeField]
        private bool invertHandednessLabels = true;

        public GestureMode CurrentMode { get; private set; }
            = GestureMode.None;

        public float TwoHandDistance { get; private set; }

        public float TwoHandDistanceDelta { get; private set; }

        public RightHandAction RightAction { get; private set; }
            = RightHandAction.None;

        public bool RightHandTracked { get; private set; }

        public HandTrackingBridge.HandState RightHandState
        {
            get;
            private set;
        }

        public bool RightHandRotating { get; private set; }

        public ZoomState LeftZoom { get; private set; }
            = ZoomState.None;

        public bool LeftHandTracked { get; private set; }

        public HandTrackingBridge.HandState LeftHandState
        {
            get;
            private set;
        }

        public bool LeftHandRotating { get; private set; }

        private float _lastTwoHandDistance = -1f;

        private bool _resetConsumed = false;
        private bool _restoreConsumed = false;

        // ============================================================
        // VOICE OVERRIDE
        // ============================================================

        private bool _voiceOverrideActive;

        private GestureMode _voiceMode =
            GestureMode.None;

        private RightHandAction _voiceRightAction =
            RightHandAction.None;

        private ZoomState _voiceZoom =
            ZoomState.None;

        private bool _voiceRightRotating;

        private float _voiceOverrideUntil = -1f;

        private float _voiceExplodeDelta;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private string GetEffectiveHandedness(
            string rawLabel)
        {
            if (!invertHandednessLabels)
                return rawLabel;

            if (rawLabel == "Left")
                return "Right";

            if (rawLabel == "Right")
                return "Left";

            return rawLabel;
        }

        private void Update()
        {
            if (HandTrackingBridge.Instance == null)
            {
                ClearHandState();

                ApplyVoiceOverrideIfActive();

                return;
            }

            var hands =
                HandTrackingBridge.Instance.Hands;

            HandTrackingBridge.HandState? rightHand =
                null;

            HandTrackingBridge.HandState? leftHand =
                null;

            foreach (var hand in hands)
            {
                if (!hand.isTracked)
                    continue;

                string effective =
                    GetEffectiveHandedness(
                        hand.handedness
                    );

                if (effective == "Right" &&
                    rightHand == null)
                {
                    rightHand = hand;
                }
                else if (effective == "Left" &&
                         leftHand == null)
                {
                    leftHand = hand;
                }
            }

            RightHandTracked =
                rightHand.HasValue;

            LeftHandTracked =
                leftHand.HasValue;

            // ========================================================
            // RIGHT HAND
            // ========================================================

            RightAction =
                RightHandAction.None;

            RightHandRotating = false;

            if (rightHand.HasValue)
            {
                var rh =
                    rightHand.Value;

                RightHandState = rh;

                if (rh.isThumbRingPinch)
                {
                    RightAction =
                        RightHandAction.Reset;
                }
                else if (rh.isThumbPinkyPinch)
                {
                    RightAction =
                        RightHandAction.Restore;
                }
                else if (rh.isThumbMiddlePinch)
                {
                    RightAction =
                        RightHandAction.Freeze;
                }
                else if (rh.isThumbIndexPinch)
                {
                    RightAction =
                        RightHandAction.Grab;
                }
                else if (rh.isFist)
                {
                    RightAction =
                        RightHandAction.Rotate;

                    RightHandRotating = true;
                }
            }

            // ========================================================
            // RESET
            // ========================================================

            if (RightAction ==
                RightHandAction.Reset)
            {
                if (!_resetConsumed)
                {
                    ExplodeManager.Instance?
                        .ResetToAssembled();

                    UndoRedoManager.Instance?
                        .PushState();

                    _resetConsumed = true;
                }
            }
            else
            {
                _resetConsumed = false;
            }

            // ========================================================
            // RESTORE
            // ========================================================

            if (RightAction ==
                RightHandAction.Restore)
            {
                if (!_restoreConsumed)
                {
                    UndoRedoManager.Instance?
                        .PushState();

                    ExplodeManager.Instance?
                        .RestoreSnapshot();

                    _restoreConsumed = true;
                }
            }
            else
            {
                _restoreConsumed = false;
            }

            // ========================================================
            // LEFT HAND
            // ========================================================

            LeftZoom =
                ZoomState.None;

            LeftHandRotating = false;

            if (leftHand.HasValue)
            {
                var lh =
                    leftHand.Value;

                LeftHandState = lh;

                if (lh.isThumbIndexPinch)
                {
                    LeftZoom =
                        ZoomState.In;
                }
                else if (lh.isThumbMiddlePinch)
                {
                    LeftZoom =
                        ZoomState.Out;
                }
                else if (lh.isFist)
                {
                    LeftHandRotating = true;
                }
            }

            // ========================================================
            // TWO HAND OPEN
            // ========================================================

            bool bothOpen =
                rightHand.HasValue &&
                leftHand.HasValue &&
                rightHand.Value.isOpenHand &&
                leftHand.Value.isOpenHand;

            if (bothOpen)
            {
                float distance =
                    Vector3.Distance(
                        GetWrist(
                            rightHand.Value
                        ),
                        GetWrist(
                            leftHand.Value
                        )
                    );

                TwoHandDistance =
                    distance;

                TwoHandDistanceDelta =
                    _lastTwoHandDistance < 0f
                        ? 0f
                        : distance -
                          _lastTwoHandDistance;

                _lastTwoHandDistance =
                    distance;

                CurrentMode =
                    Mathf.Abs(
                        TwoHandDistanceDelta
                    ) > movementEpsilon
                        ? GestureMode.ExplodeControl
                        : GestureMode.Freeze;
            }
            else
            {
                _lastTwoHandDistance = -1f;

                TwoHandDistanceDelta = 0f;

                if (RightHandRotating ||
                    LeftHandRotating)
                {
                    CurrentMode =
                        GestureMode.Rotate;
                }
                else
                {
                    switch (RightAction)
                    {
                        case RightHandAction.Reset:

                            CurrentMode =
                                GestureMode.Reset;

                            break;

                        case RightHandAction.Restore:

                            CurrentMode =
                                GestureMode.Restore;

                            break;

                        case RightHandAction.Freeze:

                            CurrentMode =
                                GestureMode.Freeze;

                            break;

                        case RightHandAction.Grab:

                            CurrentMode =
                                GestureMode.PartGrab;

                            break;

                        case RightHandAction.Rotate:

                            CurrentMode =
                                GestureMode.Rotate;

                            break;

                        default:

                            CurrentMode =
                                GestureMode.None;

                            break;
                    }
                }
            }

            // ========================================================
            // VOICE HAS FINAL PRIORITY ONLY WHILE A VOICE COMMAND
            // IS ACTIVE.
            //
            // MediaPipe hand detection itself continues normally.
            // ========================================================

            ApplyVoiceOverrideIfActive();
        }

        private void ClearHandState()
        {
            CurrentMode =
                GestureMode.None;

            RightAction =
                RightHandAction.None;

            RightHandTracked = false;

            RightHandRotating = false;

            LeftZoom =
                ZoomState.None;

            LeftHandTracked = false;

            LeftHandRotating = false;

            TwoHandDistanceDelta = 0f;

            _lastTwoHandDistance = -1f;
        }

        private void ApplyVoiceOverrideIfActive()
        {
            if (!_voiceOverrideActive)
                return;

            if (_voiceOverrideUntil >= 0f &&
                Time.unscaledTime >=
                _voiceOverrideUntil)
            {
                ClearVoiceOverride();

                return;
            }

            if (_voiceMode !=
                GestureMode.None)
            {
                CurrentMode =
                    _voiceMode;
            }

            if (_voiceRightAction !=
                RightHandAction.None)
            {
                RightAction =
                    _voiceRightAction;
            }

            if (_voiceZoom !=
                ZoomState.None)
            {
                LeftZoom =
                    _voiceZoom;
            }

            if (_voiceRightRotating)
            {
                RightHandRotating = true;
            }

            if (_voiceMode ==
                GestureMode.ExplodeControl)
            {
                TwoHandDistanceDelta =
                    _voiceExplodeDelta;
            }
        }

        // ============================================================
        // VOICE COMMAND API
        // ============================================================

        public void SetVoiceExplode(float deltaPerFrame, float duration)
        {
            _voiceOverrideActive = true;

            _voiceMode = GestureMode.ExplodeControl;

            _voiceRightAction = RightHandAction.None;

            _voiceZoom = ZoomState.None;

            _voiceRightRotating = false;

            _voiceExplodeDelta =
                Mathf.Max(0.001f, deltaPerFrame);

            _voiceOverrideUntil =
                Time.unscaledTime +
                Mathf.Max(0.1f, duration);
        }

        public void SetVoiceGrab(
            float duration)
        {
            _voiceOverrideActive = true;

            _voiceMode =
                GestureMode.PartGrab;

            _voiceRightAction =
                RightHandAction.Grab;

            _voiceZoom =
                ZoomState.None;

            _voiceRightRotating = false;

            _voiceExplodeDelta = 0f;

            _voiceOverrideUntil =
                Time.unscaledTime +
                Mathf.Max(
                    0.1f,
                    duration
                );
        }

        public void SetVoiceRotate(
            float duration)
        {
            _voiceOverrideActive = true;

            _voiceMode =
                GestureMode.Rotate;

            _voiceRightAction =
                RightHandAction.Rotate;

            _voiceZoom =
                ZoomState.None;

            _voiceRightRotating = true;

            _voiceExplodeDelta = 0f;

            _voiceOverrideUntil =
                Time.unscaledTime +
                Mathf.Max(
                    0.1f,
                    duration
                );
        }

        public void SetVoiceFreeze(
            float duration)
        {
            _voiceOverrideActive = true;

            _voiceMode =
                GestureMode.Freeze;

            _voiceRightAction =
                RightHandAction.Freeze;

            _voiceZoom =
                ZoomState.None;

            _voiceRightRotating = false;

            _voiceExplodeDelta = 0f;

            _voiceOverrideUntil =
                Time.unscaledTime +
                Mathf.Max(
                    0.1f,
                    duration
                );
        }

        public void SetVoiceZoomIn(
            float duration)
        {
            _voiceOverrideActive = true;

            _voiceMode =
                GestureMode.ZoomIn;

            _voiceRightAction =
                RightHandAction.None;

            _voiceZoom =
                ZoomState.In;

            _voiceRightRotating = false;

            _voiceExplodeDelta = 0f;

            _voiceOverrideUntil =
                Time.unscaledTime +
                Mathf.Max(
                    0.1f,
                    duration
                );
        }

        public void SetVoiceZoomOut(
            float duration)
        {
            _voiceOverrideActive = true;

            _voiceMode =
                GestureMode.ZoomOut;

            _voiceRightAction =
                RightHandAction.None;

            _voiceZoom =
                ZoomState.Out;

            _voiceRightRotating = false;

            _voiceExplodeDelta = 0f;

            _voiceOverrideUntil =
                Time.unscaledTime +
                Mathf.Max(
                    0.1f,
                    duration
                );
        }

        public void ClearVoiceOverride()
        {
            _voiceOverrideActive = false;

            _voiceMode =
                GestureMode.None;

            _voiceRightAction =
                RightHandAction.None;

            _voiceZoom =
                ZoomState.None;

            _voiceRightRotating = false;

            _voiceExplodeDelta = 0f;

            _voiceOverrideUntil = -1f;
        }

        private Vector3 GetWrist(
            HandTrackingBridge.HandState hand)
        {
            if (hand.landmarks != null &&
                hand.landmarks.Length > 0)
            {
                return hand.landmarks[0];
            }

            return Vector3.zero;
        }
    }
}