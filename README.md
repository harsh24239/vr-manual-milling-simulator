# XR-Haptic Manual Milling Trainer (Mini VR Simulation)

A small, portfolio-ready project that combines **Blender** (3D modeling) and **Unity + C#** (VR interaction, haptics, XR Interaction Toolkit) to simulate a manual milling operation with force-proportional haptic feedback. It maps directly onto research interests in **extended reality (XR)** and **haptic technologies applied to manual milling/welding**, and can be extended toward digital twins and AI-assisted process monitoring.

---

## 1. Concept

The user puts on a VR headset, picks up a virtual hand-wheel/lever (simulating a manual milling machine's feed handle), and moves the cutting tool into a workpiece. As the tool contacts material:

- A simplified **material removal simulation** (voxel or mesh-boolean based) visually "cuts" the workpiece.
- A **simulated cutting force model** (based on depth of cut, feed rate, and material hardness) drives **controller haptic rumble intensity** as a stand-in for a true force-feedback device.
- Optional: an AR mode overlays the toolpath / weld seam on a real workpiece using a phone or HMD passthrough, tying into the "industrial applications of XR" angle.

This is intentionally scoped small (1–2 week build) but demonstrates the exact intersection this profile is known for: XR + haptics + manual machining/welding.

---

## 2. Tech Stack

| Layer | Tool |
|---|---|
| 3D Asset Creation | Blender 4.x |
| Engine | Unity 2022 LTS+ |
| VR Framework | Unity XR Interaction Toolkit (OpenXR) |
| Scripting | C# |
| Optional AR | AR Foundation (for a welding/milling toolpath overlay demo) |
| Version Control | Git + GitHub |

---

## 3. Blender Tasks

1. Model a simplified **manual milling machine** (base, column, table, feed handle/hand-wheel, spindle, cutting tool).
2. Model a **workpiece block** (low-poly, subdivided enough to allow simple deformation or boolean cutting).
3. Set up **pivot points** correctly (handle rotation axis, spindle axis) — this matters for Unity joint/hinge scripting.
4. Bake simple PBR materials (metal, machined-surface, tool-steel).
5. Export as `.fbx` (Y-up, apply transforms, one file per part or a single rigged hierarchy).

```
/BlenderAssets
  ├── MillingMachine.blend
  ├── Workpiece.blend
  └── Export/
       ├── MillingMachine.fbx
       └── Workpiece.fbx
```

---

## 4. Unity Project Structure

```
/Assets
  ├── Scenes/MillingTrainer.unity
  ├── Models/ (imported FBX from Blender)
  ├── Scripts/
  │    ├── Interaction/
  │    │     ├── FeedHandleController.cs
  │    │     └── XRHapticGrabbable.cs
  │    ├── Simulation/
  │    │     ├── CuttingForceModel.cs
  │    │     └── WorkpieceCutter.cs
  │    └── UI/
  │         └── ForceReadoutUI.cs
  └── Prefabs/
```

---

## 5. Core Script 1 — Simulated Cutting Force Model

```csharp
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
```

---

## 6. Core Script 2 — Haptic Feedback on XR Controller

```csharp
using UnityEngine;
using UnityEngine.XR;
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
```

---

## 7. Core Script 3 — Workpiece Material Removal (Simplified)

```csharp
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
```

---

## 8. Suggested GitHub Repo Layout

```
xr-haptic-milling-trainer/
├── README.md                 (this file)
├── BlenderAssets/
├── UnityProject/
│    └── Assets/...
├── Docs/
│    ├── system-diagram.png
│    └── demo.gif
└── LICENSE
```

---

## 9. Stretch Extensions (optional, ties into digital twin / AI interests)

- **Digital twin mode**: stream simulated force data to a small dashboard (Unity → WebSocket → web chart) as a stand-in for a real sensor feed.
- **AR welding overlay**: use AR Foundation to project a target weld seam path onto a real plate via phone camera, scoring the user's torch tracking accuracy — reuses the same `CuttingForceModel`-style scoring pattern for a "deviation force."
- **FEM sanity-check**: precompute a simple FEM-based deflection/temperature map offline (e.g., in Python) and import it as a texture to color the workpiece in Unity, connecting the haptic/visual demo to an actual FEM result.

---

## 10. Why this fits the profile

- Uses **Blender** for asset pipeline and **Unity C#** for XR interaction — matches the exact toolchain requested.
- Directly demonstrates **XR + haptics applied to a manual milling operation**, the stated research focus.
- Small enough to build and document in a single GitHub repo with a clear README, screenshots, and a short demo GIF — ideal as a teaching/portfolio artifact.
