using UnityEngine;
[DisallowMultipleComponent]
[RequireComponent(typeof(CanvasGroup))]
public class MenuPanelFade : MonoBehaviour
{
    public float duration = .18f;
    CanvasGroup group;
    float elapsed;
    float targetAlpha;
    void Awake() { group=GetComponent<CanvasGroup>(); targetAlpha=group.alpha; }
    void OnEnable() { elapsed=0; if(group) group.alpha=0; }
    void Update() {
        elapsed+=Time.unscaledDeltaTime;
        float t=Mathf.Clamp01(elapsed/Mathf.Max(.01f,duration));
        group.alpha=targetAlpha*(1-Mathf.Pow(1-t,3));
    }
    void OnDisable() { if(group) group.alpha=targetAlpha; }
}
