using UnityEngine;

[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
public class CannonCameraShake : MonoBehaviour
{
    [Range(0, 1)] public float intensity = .35f;
    public float duration = .18f;
    float remaining, strength;
    Vector3 basePosition;
    Quaternion baseRotation;
    bool offsetApplied;
    public void Kick(float multiplier = 1)
    {
        remaining = Mathf.Max(.01f, duration);
        strength = Mathf.Min(1.5f, multiplier);
    }
    void Restore()
    {
        if (!offsetApplied) return;
        transform.localPosition = basePosition; transform.localRotation = baseRotation;
        offsetApplied = false;
    }
    // Restore before aiming/raycasting so recoil never shifts the cursor's target.
    void Update() => Restore();
    void LateUpdate()
    {
        Restore();
        if (remaining <= 0 || Time.timeScale == 0 || SceneTransition.IsTransitioning) return;
        remaining = Mathf.Max(0, remaining - Time.deltaTime);
        float weight = Mathf.Pow(remaining / Mathf.Max(.01f, duration), 2) * intensity * strength;
        basePosition = transform.localPosition; baseRotation = transform.localRotation;
        float phase = (duration - remaining) * 105;
        transform.localPosition += new Vector3(Mathf.Sin(phase) * .035f, Mathf.Cos(phase * .83f) * .025f, -.05f) * weight;
        transform.localRotation *= Quaternion.Euler(Mathf.Cos(phase) * .75f * weight, Mathf.Sin(phase * .7f) * .35f * weight, Mathf.Sin(phase) * .2f * weight);
        offsetApplied = true;
    }
    void OnDisable() { Restore(); remaining = 0; }
}
