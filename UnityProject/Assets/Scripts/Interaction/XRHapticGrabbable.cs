using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// Drives controller rumble based on CuttingForceModel output.
/// Attach to the hand/controller that "operates" the feed handle.
[RequireComponent(typeof(XRBaseController))]
public class XRHapticGrabbable : MonoBehaviour
{
    [SerializeField] private CuttingForceModel forceModel;
    [SerializeField] private float minAmplitude = 0.05f;
    [SerializeField] private float maxAmplitude = 1.0f;
    [SerializeField] private float pulseDuration = 0.05f;

    private XRBaseController controller;

    void Awake()
    {
        controller = GetComponent<XRBaseController>();
    }

    void Update()
    {
        if (forceModel == null || controller == null) return;

        if (forceModel.NormalizedIntensity01 > 0.01f)
        {
            float amplitude = Mathf.Lerp(minAmplitude, maxAmplitude, forceModel.NormalizedIntensity01);
            controller.SendHapticImpulse(amplitude, pulseDuration);
        }
    }
}
