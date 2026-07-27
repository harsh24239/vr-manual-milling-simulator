using UnityEngine;

/// Translates rotation of the virtual feed handle (hand-wheel) into
/// depth-of-cut / feed-rate values consumed by CuttingForceModel.
public class FeedHandleController : MonoBehaviour
{
    [SerializeField] private Transform handle;
    [SerializeField] private CuttingForceModel forceModel;
    [SerializeField] private float depthPerDegree = 0.002f; // mm per degree of handle rotation
    [SerializeField] private float feedSmoothing = 5f;

    private float lastAngle;
    private float currentFeedRate;

    void Start()
    {
        lastAngle = handle.localEulerAngles.y;
    }

    void Update()
    {
        float angle = handle.localEulerAngles.y;
        float delta = Mathf.DeltaAngle(lastAngle, angle);
        lastAngle = angle;

        float instantaneousFeed = Mathf.Abs(delta) / Time.deltaTime;
        currentFeedRate = Mathf.Lerp(currentFeedRate, instantaneousFeed, Time.deltaTime * feedSmoothing);

        forceModel.feedRateMMps = currentFeedRate * depthPerDegree;
        forceModel.depthOfCutMM = Mathf.Clamp(forceModel.depthOfCutMM + (delta * depthPerDegree * 0.1f), 0f, 5f);
    }
}
