using UnityEngine;

namespace GestureEngine
{
    public class IdleAutoRotate : MonoBehaviour
    {
        [SerializeField] private Transform targetToRotate;
        [SerializeField] private float idleSecondsBeforeAutoRotate = 8f;
        [SerializeField] private float autoRotateSpeed = 15f;

        private float _idleTimer = 0f;
        private Vector3 _pivotCenter;
        private bool _pivotComputed = false;

        private void ComputePivot()
        {
            var renderers = targetToRotate.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers.Length == 0)
            {
                _pivotCenter = targetToRotate.position;
                _pivotComputed = true;
                return;
            }
            Bounds combined = renderers[0].bounds;
            foreach (var r in renderers) combined.Encapsulate(r.bounds);
            _pivotCenter = combined.center;
            _pivotComputed = true;
        }

        private void Update()
        {
            if (targetToRotate == null || GestureModeResolver.Instance == null) return;

            if (!_pivotComputed) ComputePivot();

            bool anyGestureActive = GestureModeResolver.Instance.CurrentMode != GestureMode.None;

            if (anyGestureActive)
            {
                _idleTimer = 0f;
                return;
            }

            _idleTimer += Time.deltaTime;

            if (_idleTimer >= idleSecondsBeforeAutoRotate)
            {
                targetToRotate.RotateAround(_pivotCenter, Vector3.up, autoRotateSpeed * Time.deltaTime);
            }
        }
    }
}