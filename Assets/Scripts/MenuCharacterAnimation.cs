using UnityEngine;
// Uses the very same controller and imported clip as the menu.
public class MenuCharacterAnimation : MonoBehaviour
{
    [Range(0,1)] public float phase;
    public Renderer[] colorSources;
    public Renderer[] colorTargets;
    void Start()
    {
        var animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        animator.updateMode = AnimatorUpdateMode.Normal;
        animator.Play(0, 0, phase);
    }
    void LateUpdate()
    {
        if (colorSources == null || colorTargets == null) return;
        for (int i=0; i<Mathf.Min(colorSources.Length,colorTargets.Length); i++)
            if (colorSources[i] && colorTargets[i] && colorTargets[i].sharedMaterial != colorSources[i].sharedMaterial)
                colorTargets[i].sharedMaterial = colorSources[i].sharedMaterial;
    }
}

