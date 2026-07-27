using UnityEngine;

/// Simplified visual material-removal effect: disables/shrinks voxel
/// "chunks" of the workpiece when the tool tip stays inside them
/// long enough at sufficient force. Not a true CSG boolean — kept
/// lightweight for a small demo project.
public class WorkpieceCutter : MonoBehaviour
{
    [SerializeField] private Transform toolTip;
    [SerializeField] private CuttingForceModel forceModel;
    [SerializeField] private Collider[] voxelChunks;
    [SerializeField] private float removalForceThreshold = 0.2f; // normalized

    void Update()
    {
        if (forceModel.NormalizedIntensity01 < removalForceThreshold) return;

        foreach (var chunk in voxelChunks)
        {
            if (!chunk.gameObject.activeSelf) continue;

            if (chunk.bounds.Contains(toolTip.position))
            {
                chunk.gameObject.SetActive(false); // "removed" material
                break; // remove one chunk per frame for a gradual effect
            }
        }
    }
}
