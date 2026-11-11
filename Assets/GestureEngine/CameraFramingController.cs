using UnityEngine;

namespace GestureEngine
{
    public class CameraFramingController : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private float framingFOVOffset = -8f;
        [SerializeField] private float easeSpeed = 3f;

        private float _originalFOV;
        private bool _hasOriginal = false;
        private bool _wasGrabbing = false;

        private void Start()
        {
            if (cam == null) cam = Camera.main;
        }

        private void Update()
        {
            if (cam == null || PartGrabController.Instance == null || GestureModeResolver.Instance == null) return;

            bool isGrabbing = GestureModeResolver.Instance.CurrentMode == GestureMode.PartGrab
                               && !PartGrabController.Instance.IsGrabbingWholeEngine;

            if (isGrabbing && !_wasGrabbing)
            {
                _originalFOV = cam.fieldOfView;
                _hasOriginal = true;
            }

            if (isGrabbing && _hasOriginal)
            {
                float targetFOV = _originalFOV + framingFOVOffset;
                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * easeSpeed);
            }
            else if (!isGrabbing && _hasOriginal)
            {
                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, _originalFOV, Time.deltaTime * easeSpeed);
                if (Mathf.Abs(cam.fieldOfView - _originalFOV) < 0.05f)
                {
                    cam.fieldOfView = _originalFOV;
                    _hasOriginal = false;
                }
            }

            _wasGrabbing = isGrabbing;
        }
    }
}