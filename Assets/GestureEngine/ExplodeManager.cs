using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GestureEngine
{
    public class ExplodeManager : MonoBehaviour
    {
        public static ExplodeManager Instance { get; private set; }

        [Header("Target")]
        [SerializeField] private Transform engineRoot;

        [Header("Explode Settings")]
        [SerializeField] private float explodeStrength = 1.5f;
        [SerializeField] private float sensitivity = 2.0f;
        [SerializeField] private float minPartDistance = 0.01f;

        [Header("Reassemble Protection")]
        [Tooltip("Time during which explosion input is ignored after reassembly.")]
        [SerializeField] private float reassembleProtectionTime = 1.5f;

        private class PartData
        {
            public Transform transform;
            public Vector3 assembledWorldPos;
            public Vector3 explodeDirection;
            public float distanceFromCenter;
        }

        private readonly List<PartData> _parts = new List<PartData>();
        private readonly HashSet<Transform> _grabbedParts =
            new HashSet<Transform>();

        private Vector3 _center;

        private float _explosionProgress = 0f;

        private Dictionary<Transform, Vector3> _snapshot =
            new Dictionary<Transform, Vector3>();

        private bool _hasSnapshot = false;

        // ---------------------------------------------------------
        // REASSEMBLE PROTECTION
        // ---------------------------------------------------------

        private bool _reassembleProtectionActive = false;
        private float _reassembleProtectionEndTime = -1f;

        // ---------------------------------------------------------
        // PUBLIC PROPERTIES
        // ---------------------------------------------------------

        public float ExplosionProgress => _explosionProgress;

        public bool IsReassembleProtected
        {
            get
            {
                return _reassembleProtectionActive &&
                       Time.unscaledTime < _reassembleProtectionEndTime;
            }
        }

        // ---------------------------------------------------------
        // UNITY
        // ---------------------------------------------------------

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
            if (engineRoot == null)
            {
                Debug.LogError(
                    "ExplodeManager: engineRoot is not assigned."
                );

                enabled = false;
                return;
            }

            CollectParts();
        }

        private void Update()
        {
            if (GestureModeResolver.Instance == null ||
                _parts.Count == 0)
            {
                return;
            }

            // -----------------------------------------------------
            // REASSEMBLE PROTECTION
            // -----------------------------------------------------

            if (_reassembleProtectionActive)
            {
                if (Time.unscaledTime < _reassembleProtectionEndTime)
                {
                    // FORCE THE ENGINE TO STAY ASSEMBLED.
                    _explosionProgress = 0f;

                    ApplyExplosionProgress();

                    return;
                }

                _reassembleProtectionActive = false;
                _reassembleProtectionEndTime = -1f;

                Debug.Log(
                    "ExplodeManager: reassemble protection ended."
                );
            }

            // -----------------------------------------------------
            // NORMAL EXPLOSION CONTROL
            // -----------------------------------------------------

            var mode =
                GestureModeResolver.Instance.CurrentMode;

            if (mode == GestureMode.ExplodeControl)
            {
                float delta =
                    GestureModeResolver.Instance.TwoHandDistanceDelta;

                _explosionProgress =
                    Mathf.Clamp01(
                        _explosionProgress +
                        delta * sensitivity
                    );

                ApplyExplosionProgress();

                _hasSnapshot = false;
            }
        }

        // ---------------------------------------------------------
        // COLLECT ENGINE PARTS
        // ---------------------------------------------------------

        private void CollectParts()
        {
            _parts.Clear();

            var renderers =
                engineRoot.GetComponentsInChildren<MeshRenderer>(true);

            if (renderers.Length == 0)
            {
                Debug.LogWarning(
                    "ExplodeManager: no MeshRenderers found under engineRoot."
                );

                return;
            }

            Bounds combined = renderers[0].bounds;

            foreach (var r in renderers)
            {
                combined.Encapsulate(r.bounds);
            }

            _center = combined.center;

            foreach (var r in renderers)
            {
                Transform t = r.transform;

                Vector3 worldPos = t.position;

                Vector3 offset =
                    worldPos - _center;

                float dist =
                    offset.magnitude;

                Vector3 direction =
                    dist > minPartDistance
                        ? offset.normalized
                        : Random.onUnitSphere;

                _parts.Add(
                    new PartData
                    {
                        transform = t,
                        assembledWorldPos = worldPos,
                        explodeDirection = direction,
                        distanceFromCenter =
                            Mathf.Max(
                                dist,
                                minPartDistance
                            )
                    }
                );
            }

            Debug.Log(
                $"ExplodeManager: collected {_parts.Count} parts for explode."
            );
        }

        // ---------------------------------------------------------
        // APPLY EXPLOSION
        // ---------------------------------------------------------

        private void ApplyExplosionProgress()
        {
            for (int i = 0; i < _parts.Count; i++)
            {
                var part = _parts[i];

                if (_grabbedParts.Contains(part.transform))
                {
                    continue;
                }

                Vector3 exploded =
                    part.assembledWorldPos +
                    part.explodeDirection *
                    explodeStrength *
                    part.distanceFromCenter;

                part.transform.position =
                    Vector3.Lerp(
                        part.assembledWorldPos,
                        exploded,
                        _explosionProgress
                    );
            }
        }

        // ---------------------------------------------------------
        // PART GRABBING
        // ---------------------------------------------------------

        public void SetPartGrabbed(
            Transform part,
            bool grabbed)
        {
            if (part == null)
            {
                return;
            }

            if (grabbed)
            {
                _grabbedParts.Add(part);

                CaptureSnapshotIfNeeded();
            }
            else
            {
                _grabbedParts.Remove(part);
            }
        }

        // ---------------------------------------------------------
        // SNAPSHOT
        // ---------------------------------------------------------

        private void CaptureSnapshotIfNeeded()
        {
            if (_hasSnapshot)
            {
                return;
            }

            _snapshot.Clear();

            foreach (var part in _parts)
            {
                if (part.transform != null)
                {
                    _snapshot[part.transform] =
                        part.transform.position;
                }
            }

            _hasSnapshot = true;
        }

        // ---------------------------------------------------------
        // REASSEMBLE
        // ---------------------------------------------------------

        public void ResetToAssembled()
        {
            Debug.Log(
                "ExplodeManager: RESETTING ENGINE TO ASSEMBLED."
            );

            // Stop any previous protection state.
            _reassembleProtectionActive = false;
            _reassembleProtectionEndTime = -1f;

            // Force progress to zero.
            _explosionProgress = 0f;

            // Parts should no longer be considered grabbed.
            _grabbedParts.Clear();

            // Snapshot is no longer valid.
            _hasSnapshot = false;

            // Immediately place every part back.
            ApplyExplosionProgress();

            // IMPORTANT:
            // Prevent the next few frames from exploding again.
            StartReassembleProtection(
                reassembleProtectionTime
            );
        }

        // ---------------------------------------------------------
        // START REASSEMBLE LOCK
        // ---------------------------------------------------------

        public void StartReassembleProtection()
        {
            StartReassembleProtection(
                reassembleProtectionTime
            );
        }

        public void StartReassembleProtection(
            float duration)
        {
            float safeDuration =
                Mathf.Max(
                    0.1f,
                    duration
                );

            _reassembleProtectionActive = true;

            _reassembleProtectionEndTime =
                Time.unscaledTime +
                safeDuration;

            // Force assembled immediately.
            _explosionProgress = 0f;

            ApplyExplosionProgress();

            Debug.Log(
                $"ExplodeManager: reassemble protection ACTIVE for {safeDuration:F2} seconds."
            );
        }

        // ---------------------------------------------------------
        // CANCEL REASSEMBLE PROTECTION
        // ---------------------------------------------------------

        public void CancelReassembleProtection()
        {
            _reassembleProtectionActive = false;
            _reassembleProtectionEndTime = -1f;

            Debug.Log(
                "ExplodeManager: reassemble protection cancelled."
            );
        }

        // ---------------------------------------------------------
        // RESTORE SNAPSHOT
        // ---------------------------------------------------------

        public void RestoreSnapshot()
        {
            if (!_hasSnapshot)
            {
                return;
            }

            // Restore should also stop reassemble protection.
            CancelReassembleProtection();

            _grabbedParts.Clear();

            foreach (var part in _parts)
            {
                if (part.transform == null)
                {
                    continue;
                }

                if (_snapshot.TryGetValue(
                    part.transform,
                    out Vector3 pos))
                {
                    part.transform.position = pos;
                }
            }
        }

        // ---------------------------------------------------------
        // GET ALL PARTS
        // ---------------------------------------------------------

        public IEnumerable<Transform> GetAllParts()
        {
            return _parts
                .Where(p => p.transform != null)
                .Select(p => p.transform);
        }

        // ---------------------------------------------------------
        // CAPTURE ALL POSITIONS
        // ---------------------------------------------------------

        public Dictionary<Transform, Vector3>
            CaptureAllPositions()
        {
            var dict =
                new Dictionary<Transform, Vector3>();

            foreach (var part in _parts)
            {
                if (part.transform != null)
                {
                    dict[part.transform] =
                        part.transform.position;
                }
            }

            return dict;
        }

        // ---------------------------------------------------------
        // APPLY SAVED POSITIONS
        // ---------------------------------------------------------

        public void ApplyPositions(
            Dictionary<Transform, Vector3> positions,
            float explosionProgress)
        {
            if (positions == null)
            {
                return;
            }

            CancelReassembleProtection();

            _explosionProgress =
                Mathf.Clamp01(
                    explosionProgress
                );

            _grabbedParts.Clear();

            foreach (var part in _parts)
            {
                if (part.transform == null)
                {
                    continue;
                }

                if (positions.TryGetValue(
                    part.transform,
                    out Vector3 pos))
                {
                    part.transform.position = pos;
                }
            }
        }
    }
}