using UnityEngine;

namespace GestureEngine
{
    public class RotationController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform targetToRotate;

        [Header("Sensitivity")]
        [SerializeField] private float horizontalSensitivity = 220f;
        [SerializeField] private float verticalSensitivity = 220f;

        [Header("Rotation Range")]
        [SerializeField] private bool unrestrictedPitch = true;
        [SerializeField] private float pitchClampMin = -80f;
        [SerializeField] private float pitchClampMax = 80f;

        [Header("Direction")]
        [SerializeField] private bool invertYaw = true;
        [SerializeField] private bool invertPitch = false;

        [Header("Stability")]
        [SerializeField] private float deadZone = 0.0015f;
        [SerializeField] private int maxMissedFrames = 6;

        private const int WRIST = 0;

        private bool _hasLastRightPos = false;
        private Vector3 _lastRightPos;
        private int _missedRightFrames = 0;

        private bool _hasLastLeftPos = false;
        private Vector3 _lastLeftPos;
        private int _missedLeftFrames = 0;

        private float _yaw = 0f;
        private float _pitch = 0f;

        private Vector3 _pivotCenter;
        private Vector3 _initialOffset;
        private Quaternion _initialRotation;
        private bool _initialized = false;

        private void Initialize()
        {
            var renderers = targetToRotate.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers.Length == 0)
            {
                _pivotCenter = targetToRotate.position;
            }
            else
            {
                Bounds combined = renderers[0].bounds;
                foreach (var r in renderers) combined.Encapsulate(r.bounds);
                _pivotCenter = combined.center;
            }

            _initialOffset = targetToRotate.position - _pivotCenter;
            _initialRotation = targetToRotate.rotation;
            _initialized = true;
        }

        private void Update()
        {
            if (targetToRotate == null || GestureModeResolver.Instance == null)
            {
                _hasLastRightPos = false;
                _hasLastLeftPos = false;
                return;
            }

            if (!_initialized)
            {
                Initialize();
            }

            bool rotationApplied = false;

            bool rightRotating = GestureModeResolver.Instance.RightHandTracked
                                  && GestureModeResolver.Instance.RightHandRotating;

            if (rightRotating)
            {
                _missedRightFrames = 0;
                var rh = GestureModeResolver.Instance.RightHandState;
                if (rh.landmarks != null && rh.landmarks.Length > WRIST)
                {
                    Vector3 pos = rh.landmarks[WRIST];
                    if (_hasLastRightPos)
                    {
                        Vector3 delta = pos - _lastRightPos;
                        if (delta.magnitude >= deadZone)
                        {
                            ApplyDelta(delta);
                            rotationApplied = true;
                        }
                    }
                    _lastRightPos = pos;
                    _hasLastRightPos = true;
                }
            }
            else
            {
                _missedRightFrames++;
                if (_missedRightFrames > maxMissedFrames)
                {
                    _hasLastRightPos = false;
                }
            }

            bool leftRotating = GestureModeResolver.Instance.LeftHandTracked
                                 && GestureModeResolver.Instance.LeftHandRotating;

            if (leftRotating)
            {
                _missedLeftFrames = 0;
                var lh = GestureModeResolver.Instance.LeftHandState;
                if (lh.landmarks != null && lh.landmarks.Length > WRIST)
                {
                    Vector3 pos = lh.landmarks[WRIST];
                    if (_hasLastLeftPos)
                    {
                        Vector3 delta = pos - _lastLeftPos;
                        if (delta.magnitude >= deadZone)
                        {
                            ApplyDelta(delta);
                            rotationApplied = true;
                        }
                    }
                    _lastLeftPos = pos;
                    _hasLastLeftPos = true;
                }
            }
            else
            {
                _missedLeftFrames++;
                if (_missedLeftFrames > maxMissedFrames)
                {
                    _hasLastLeftPos = false;
                }
            }

            if (rotationApplied)
            {
                ApplyRotation();
            }
        }

        private void ApplyDelta(Vector3 delta)
        {
            float yawSign = invertYaw ? -1f : 1f;
            float pitchSign = invertPitch ? -1f : 1f;

            _yaw += delta.x * horizontalSensitivity * yawSign;
            _yaw = WrapAngle(_yaw);

            float pitchDelta = -delta.y * verticalSensitivity * pitchSign;
            if (unrestrictedPitch)
            {
                _pitch += pitchDelta;
                _pitch = WrapAngle(_pitch);
            }
            else
            {
                _pitch = Mathf.Clamp(_pitch + pitchDelta, pitchClampMin, pitchClampMax);
            }
        }

        private float WrapAngle(float angle)
        {
            if (angle > 360f) angle -= 360f;
            if (angle < -360f) angle += 360f;
            return angle;
        }

        private void ApplyRotation()
        {
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            targetToRotate.position = _pivotCenter + rot * _initialOffset;
            targetToRotate.rotation = rot * _initialRotation;
        }

        public void ResetRotation()
        {
            _yaw = 0f;
            _pitch = 0f;
            if (_initialized)
            {
                ApplyRotation();
            }
        }
    }
}