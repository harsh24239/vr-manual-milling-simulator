using UnityEngine;

/// Computes a simplified cutting force from feed rate, depth of cut,
/// and material hardness (Kienzle-style simplified model), then
/// exposes a 0-1 normalized intensity for haptics/UI.
public class CuttingForceModel : MonoBehaviour
{
    [Header("Material Properties")]
    [SerializeField] private float specificCuttingForceKc = 2000f; // N/mm^2 (mild steel-ish)
    [SerializeField] private float materialExponent = 0.75f;

    [Header("Live Cutting Parameters")]
    [Range(0f, 5f)] public float depthOfCutMM = 0f;
    [Range(0f, 200f)] public float feedRateMMps = 0f;

    public float LastForceNewtons { get; private set; }
    public float NormalizedIntensity01 { get; private set; }

    [SerializeField] private float maxExpectedForce = 500f;

    void Update()
    {
        // Simplified specific cutting force law: F = Kc * (depth * feed)^(1 - exponent)
        float chipLoad = Mathf.Max(0.0001f, depthOfCutMM * feedRateMMps);
        LastForceNewtons = specificCuttingForceKc * Mathf.Pow(chipLoad, 1f - materialExponent) * 0.001f;

        NormalizedIntensity01 = Mathf.Clamp01(LastForceNewtons / maxExpectedForce);
    }
}
