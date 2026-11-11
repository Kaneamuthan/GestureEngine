using UnityEngine;

namespace GestureEngine
{
    public class PartColliderSetup : MonoBehaviour
    {
        [SerializeField] private Transform engineRoot;

        private void Start()
        {
            if (engineRoot == null)
            {
                Debug.LogError("PartColliderSetup: engineRoot is not assigned.");
                return;
            }

            var meshFilters = engineRoot.GetComponentsInChildren<MeshFilter>(true);
            int added = 0;

            foreach (var mf in meshFilters)
            {
                if (mf.sharedMesh == null) continue;
                if (mf.GetComponent<Collider>() != null) continue;

                var collider = mf.gameObject.AddComponent<MeshCollider>();
                collider.sharedMesh = mf.sharedMesh;
                collider.convex = false;
                added++;
            }

            Debug.Log($"PartColliderSetup: added colliders to {added} parts.");
        }
    }
}