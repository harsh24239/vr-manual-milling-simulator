using UnityEngine;
using UnityEngine.UI;

/// Simple world-space UI readout showing live simulated cutting force,
/// useful for demo videos/screenshots on the resume/portfolio page.
public class ForceReadoutUI : MonoBehaviour
{
    [SerializeField] private CuttingForceModel forceModel;
    [SerializeField] private Text forceText;
    [SerializeField] private Slider intensityBar;

    void Update()
    {
        if (forceModel == null) return;

        if (forceText != null)
            forceText.text = $"Cutting Force: {forceModel.LastForceNewtons:F1} N";

        if (intensityBar != null)
            intensityBar.value = forceModel.NormalizedIntensity01;
    }
}
