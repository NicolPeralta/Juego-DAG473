using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class CodigoJugador : MonoBehaviour
{
    public GameObject[] prefabs;
    public float velocidadLanzamiento = 12f, velocidadMultiplicador = 1.5f;
    public float alturaParabola = 6f, arcMultiplier = 1.2f;
    public Camera camara;
    public float tiempoEntreDisparos = 1f;
    [Min(0f)] public float tiempoEntreDisparosDerechos = 5f;
    public AudioClip launchSfx, impactSfxPrefab;
    [HideInInspector] public int defaultVolleySize = 1;
    public float volleySeparation = .28f;
    CannonAimer cannon;
    GameManager manager;
    int puntos;
    float lastShot = -Mathf.Infinity;
    float lastRightShot = -Mathf.Infinity;
    public int Puntos => puntos;
    float ArcadeRoundIncrease => manager != null ? manager.InfiniteRoundIncrease : 0f;
    public float ShotSpeed => GameSettings.IsArcade ? Mathf.Clamp(GameSettings.ArcadeProjectileSpeed, 10, 60) + ArcadeRoundIncrease
        : Mathf.Max(1, velocidadLanzamiento * velocidadMultiplicador);
    public float LeftCooldown => GameSettings.IsArcade ? 1f / (Mathf.Clamp(GameSettings.ArcadeShotsPerSecond, 1, 10) + ArcadeRoundIncrease) : tiempoEntreDisparos;

    void Awake()
    {
        cannon = GetComponent<CannonAimer>();
        manager = FindFirstObjectByType<GameManager>();
    }

    // Height follows flight time squared: close shots have a very shallow arc.
    public float ArcHeight(Vector3 start, Vector3 end)
    {
        float duration = Vector3.Distance(start, end) / ShotSpeed;
        float height = 9.81f * duration * duration / 8f;
        return Mathf.Min(Mathf.Max(0, alturaParabola), height * Mathf.Max(0, arcMultiplier));
    }

    void Update()
    {
        if (SceneTransition.IsTransitioning || Time.timeScale == 0 || camara == null || Mouse.current == null) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        bool spreadShot = Mouse.current.rightButton.wasPressedThisFrame && UsesSplitShotControls;
        if (!Mouse.current.leftButton.wasPressedThisFrame && !spreadShot) return;
        Ray ray = camara.ScreenPointToRay(Mouse.current.position.ReadValue());
        Vector3 target = cannon != null ? cannon.GetAimPoint(ray, out _) : ray.GetPoint(50);
        if (spreadShot) TryFireAt(target, true);
        else if (Mouse.current.leftButton.wasPressedThisFrame) TryFireAt(target);
    }

    bool UsesSplitShotControls => GameSettings.SelectedDifficulty == GameSettings.Difficulty.Medio
        || GameSettings.SelectedDifficulty == GameSettings.Difficulty.Dificil || GameSettings.IsArcade;

    public bool TryFireAt(Vector3 target) => TryFireAt(target, false);

    public bool TryFireAt(Vector3 target, bool spreadShot)
    {
        if (SceneTransition.IsTransitioning || Time.timeScale == 0 || (manager != null && !manager.IsPlaying)) return false;
        if (spreadShot && !UsesSplitShotControls) return false;
        float lastFireTime = spreadShot ? lastRightShot : lastShot;
        float cooldown = spreadShot ? tiempoEntreDisparosDerechos : LeftCooldown;
        if (Time.time - lastFireTime < cooldown || prefabs == null || prefabs.Length == 0) return false;
        Vector3 origin = cannon != null && cannon.Muzzle != null ? cannon.Muzzle.position : transform.position;
        spreadShot &= UsesSplitShotControls;
        int count = spreadShot ? 3 : 1;
        Vector3 direction = (target - origin).normalized;
        Vector3 side = Vector3.Cross(Vector3.up, direction).normalized;
        if (side.sqrMagnitude < .001f) side = camara != null ? camara.transform.right : Vector3.right;
        var validPrefabs = System.Array.FindAll(prefabs, candidate => candidate != null);
        if (validPrefabs.Length == 0) return false;
        var prefab = validPrefabs[Random.Range(0, validPrefabs.Length)];
        // Medium/hard: the centre shot follows the cursor; the others fan out horizontally.
        for (int i = 0; i < count; i++)
        {
            float angle = spreadShot && i > 0 ? (i == 1 ? -27f : 27f) : 0f;
            // Keep visible candy meshes apart at the muzzle instead of overlapping three surfaces.
            float offset = angle == 0 ? 0 : Mathf.Sign(angle) * Mathf.Max(.72f, volleySeparation);
            Vector3 start = origin + side * offset;
            Vector3 shotTarget = angle == 0f ? target
                : start + Quaternion.AngleAxis(angle, Vector3.up) * (target - origin);
            var candy = Instantiate(prefab, start, Quaternion.identity);
            var shot = candy.GetComponent<LanzadorObjeto>();
            if (shot == null) shot = candy.AddComponent<LanzadorObjeto>();
            shot.codigoJugador = this;
            shot.gameManager = manager;
            shot.impactSfx = impactSfxPrefab;
            shot.Launch(shotTarget, ShotSpeed, transform, ArcHeight(start, shotTarget));
            Destroy(candy, 12f);
        }
        AudioManager.Instance?.PlaySfx(launchSfx);
        ProjectileEffects.RedSmoke(origin, cannon != null ? cannon.MuzzleDirection : direction);
        if (camara != null)
        {
            var shake = camara.GetComponent<CannonCameraShake>();
            if (shake != null) shake.Kick(spreadShot ? 1.25f : 1f);
        }
        if (spreadShot) lastRightShot = Time.time;
        else lastShot = Time.time;
        return true;
    }

    public void SumarPunto()
    {
        puntos++;
        if (puntos == 51) GameProgress.UnlockForScore(puntos);
    }
    public float GetCooldown01() => LeftCooldown <= 0 ? 0 : 1f - Mathf.Clamp01((Time.time - lastShot) / LeftCooldown);
    public float GetRightCooldown01() => tiempoEntreDisparosDerechos <= 0 ? 0 : 1f - Mathf.Clamp01((Time.time - lastRightShot) / tiempoEntreDisparosDerechos);
}
