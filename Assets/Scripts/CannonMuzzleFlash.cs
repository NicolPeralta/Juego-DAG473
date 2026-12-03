using UnityEngine;

public class CannonMuzzleFlash : MonoBehaviour
{
    Light flash;
    float life;
    public static void Emit(Vector3 position)
    {
        var go = new GameObject("Destello cálido del disparo"); go.transform.position = position;
        var fx = go.AddComponent<CannonMuzzleFlash>(); fx.flash = go.AddComponent<Light>();
        fx.flash.type = LightType.Point; fx.flash.color = new Color(1, .34f, .12f);
        fx.flash.range = 4; fx.flash.shadows = LightShadows.None; fx.life = .12f;
    }
    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0) { Destroy(gameObject); return; }
        flash.intensity = 3f * Mathf.Pow(life / .12f, 2);
    }
}
