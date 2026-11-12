using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject[] objetos, easyObjects, mediumObjects, hardObjects;
    public float alturaSubida = 4f;
    public float velocidadMovimiento = 5f, tiempoVisible = 3f, tiempoEntreObjetos = 2f;
    public float roundLength = 30f;
    [Min(1)] public int levelCount = 3;
    public const int RoundsPerLevel = 3;
    public bool IsPlaying { get; private set; }
    public int CurrentLevel { get; private set; } = 1;
    public int CurrentRound { get; private set; } = 1;
    public int TotalRounds => GameSettings.IsArcade ? Mathf.Max(1, GameSettings.ArcadeRounds) : RoundsPerLevel;
    public int TotalLevels => GameSettings.IsArcade ? 1 : Mathf.Max(1, levelCount);
    public bool IsEnding { get; private set; }
    public bool IsInfinite => GameSettings.IsArcade && GameSettings.ArcadeInfinite;
    public float InfiniteRoundIncrease => IsInfinite ? Mathf.Max(0, CurrentRound - 1) * .1f : 0f;
    public int CandiesPerShot => 1;
    public float RoundLength => roundLength;
    public float CurrentRoundElapsed { get; private set; }
    public float GameDuration => IsInfinite ? Mathf.Infinity : (float)TotalLevels * TotalRounds * roundLength;
    public IReadOnlyCollection<GameObject> ActiveTargets => activeTargets;
    public GameObject ActiveTarget
    {
        get { foreach (var target in activeTargets) return target; return null; }
    }
    readonly List<GameObject> targets = new List<GameObject>();
    readonly Dictionary<GameObject, Vector3> origins = new Dictionary<GameObject, Vector3>();
    readonly HashSet<GameObject> scored = new HashSet<GameObject>();
    readonly HashSet<GameObject> activeTargets = new HashSet<GameObject>();
    class Appearance
    {
        public GameObject target;
        public Vector3 start;
        public int phase;
        public float elapsed;
    }
    GameObject previous;
    Coroutine appearances;

    Keyboard codeKeyboard;
    int finishCodeIndex;
    const string FinishCode = "NICO";

    void OnEnable() => BindKeyboard();
    void Update()
    {
        if (codeKeyboard != Keyboard.current) BindKeyboard();
    }
    void BindKeyboard()
    {
        if (codeKeyboard != null) codeKeyboard.onTextInput -= ProcessFinishCode;
        codeKeyboard = Keyboard.current;
        finishCodeIndex = 0;
        if (codeKeyboard != null) codeKeyboard.onTextInput += ProcessFinishCode;
    }
    void OnDisable()
    {
        if (codeKeyboard != null) codeKeyboard.onTextInput -= ProcessFinishCode;
        codeKeyboard = null;
        finishCodeIndex = 0;
    }
    public void ProcessFinishCode(char character)
    {
        if (IsEnding) return;
        var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected != null && (selected.GetComponent<TMP_InputField>() != null || selected.GetComponent<UnityEngine.UI.InputField>() != null))
        {
            finishCodeIndex = 0;
            return;
        }
        char key = char.ToUpperInvariant(character);
        finishCodeIndex = key == FinishCode[finishCodeIndex] ? finishCodeIndex + 1 : key == 'N' ? 1 : 0;
        if (finishCodeIndex != FinishCode.Length) return;
        finishCodeIndex = 0;
        GameProgress.UnlockArcade();
        FinishGame();
    }

    void Start()
    {
        GameSettings.ApplyDifficulty(GameSettings.SelectedDifficulty);
        var chosen = GameSettings.SelectedDifficulty == GameSettings.Difficulty.Facil ? easyObjects : mediumObjects;
        if (chosen == null || chosen.Length == 0) chosen = objetos;
        if (objetos != null)
            foreach (var target in objetos)
                if (target != null && !origins.ContainsKey(target)) origins.Add(target, target.transform.position);
        if (chosen != null)
            foreach (var target in chosen)
            {
                if (target == null || targets.Contains(target) || targets.Count >= GameSettings.TargetCount) continue;
                targets.Add(target);
                if (!origins.ContainsKey(target)) origins.Add(target, target.transform.position);
            }
        foreach (var pair in origins) pair.Key.SetActive(targets.Contains(pair.Key));
        StartCoroutine(RunLevels());
    }

    public void ApplyProgression()
    {
        if (GameSettings.IsArcade)
        {
            // Recalculate from the chosen base values so repeated calls never compound.
            float increase = InfiniteRoundIncrease;
            velocidadMovimiento = GameSettings.VelocidadMovimiento + increase;
            tiempoVisible = Mathf.Max(.5f, GameSettings.TiempoVisible - increase);
            tiempoEntreObjetos = Mathf.Max(.1f, GameSettings.TiempoEntreObjetos - increase);
            return;
        }
        float progression = GameSettings.IsArcade ? 1f : 1f + (CurrentLevel - 1) * .2f + (CurrentRound - 1) * .06f;
        velocidadMovimiento = Mathf.Min(18f, GameSettings.VelocidadMovimiento * progression);
        tiempoVisible = Mathf.Max(GameSettings.IsArcade ? .5f : .7f, GameSettings.TiempoVisible / progression);
        tiempoEntreObjetos = Mathf.Max(GameSettings.IsArcade ? .25f : .3f, GameSettings.TiempoEntreObjetos / progression);
    }

    IEnumerator RunLevels()
    {
        for (int level = 1; level <= TotalLevels; level++)
        {
            CurrentLevel = level;
            for (int round = 1; IsInfinite || round <= TotalRounds; round++)
            {
                CurrentRound = round;
                CurrentRoundElapsed = 0;
                ApplyProgression();
                var banner = gameObject.AddComponent<StartCountdown>();
                string title = GameSettings.IsArcade
                    ? $"ARCADE\nRONDA {round} / {(IsInfinite ? "∞" : TotalRounds.ToString())}"
                    : $"NIVEL {level}\nRONDA {round} / {TotalRounds}";
                yield return banner.Play(title, level == 1 && round == 1);
                IsPlaying = true;
                appearances = StartCoroutine(ControlTargets());
                while (CurrentRoundElapsed < roundLength)
                {
                    yield return null;
                    CurrentRoundElapsed = Mathf.Min(roundLength, CurrentRoundElapsed + Time.deltaTime);
                }
                IsPlaying = false;
                if (appearances != null) StopCoroutine(appearances);
                activeTargets.Clear();
                foreach (var shot in FindObjectsByType<LanzadorObjeto>(FindObjectsSortMode.None)) Destroy(shot.gameObject);
                yield return LowerAll();
            }
        }
        IsEnding = true;
        yield return CompleteGame();
    }

    public void FinishGame()
    {
        if (IsEnding) return;
        IsEnding = true;
        IsPlaying = false;
        StopAllCoroutines();
        foreach (var banner in GetComponents<StartCountdown>()) Destroy(banner);
        var pause = FindFirstObjectByType<PauseController>();
        if (pause != null) pause.Resume();
        Time.timeScale = 1;
        AudioListener.pause = false;
        StartCoroutine(CompleteGame());
    }

    IEnumerator CompleteGame()
    {
        IsPlaying = false;
        activeTargets.Clear();
        foreach (var shot in FindObjectsByType<LanzadorObjeto>(FindObjectsSortMode.None)) Destroy(shot.gameObject);
        yield return LowerAll();
        var finish = gameObject.AddComponent<StartCountdown>();
        yield return finish.PlayMessage("¡PARTIDA COMPLETADA!", 2f);
        var player = FindFirstObjectByType<CodigoJugador>();
        var scoreboard = FindFirstObjectByType<ScoreboardUI>();
        if (scoreboard != null) scoreboard.ShowName(player != null ? player.Puntos : 0);
        else Debug.LogError("Falta ScoreboardUI para guardar el puntaje.");
    }

    IEnumerator ControlTargets()
    {
        while (IsPlaying)
        {
            if (targets.Count == 0) { yield return null; continue; }
            var available = new List<GameObject>(targets);
            var wave = new List<Appearance>();
            int count = Mathf.Clamp(GameSettings.ConcurrentTargets, 1, available.Count);
            for (int i = 0; i < count; i++)
            {
                int index = Random.Range(0, available.Count);
                if (i == 0 && available.Count > 1 && available[index] == previous) index = (index + 1) % available.Count;
                var target = available[index]; available.RemoveAt(index);
                if (i == 0) previous = target;
                scored.Remove(target); activeTargets.Add(target);
                wave.Add(new Appearance { target = target, start = origins[target] });
            }
            // One coroutine owns the entire wave, so a round break stops all children together.
            bool complete = false;
            while (!complete)
            {
                complete = true;
                foreach (var item in wave)
                {
                    if (item.phase == 3) continue;
                    complete = false;
                    if (item.phase < 2 && (scored.Contains(item.target) || (item.phase == 1 && item.elapsed >= tiempoVisible)))
                    {
                        activeTargets.Remove(item.target);
                        item.phase = 2; item.elapsed = 0; item.start = item.target.transform.position;
                    }
                    if (item.phase == 1) { item.elapsed += Time.deltaTime; continue; }
                    item.elapsed = Mathf.Min(1, item.elapsed + Time.deltaTime * velocidadMovimiento);
                    Vector3 end = origins[item.target] + (item.phase == 0 ? Vector3.up * alturaSubida : Vector3.zero);
                    item.target.transform.position = Vector3.Lerp(item.start, end, Mathf.SmoothStep(0, 1, item.elapsed));
                    if (item.elapsed >= 1) { item.phase++; item.elapsed = 0; }
                }
                yield return null;
            }
            yield return new WaitForSeconds(tiempoEntreObjetos);
        }
    }

    IEnumerator LowerAll()
    {
        var starts = new Dictionary<GameObject, Vector3>();
        foreach (var target in targets) starts[target] = target.transform.position;
        float t = 0;
        while (t < 1)
        {
            t = Mathf.Min(1, t + Time.deltaTime / .35f);
            foreach (var target in targets) target.transform.position = Vector3.Lerp(starts[target], origins[target], Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
    }

    // One score per appearance, even when a volley lands simultaneously.
    public bool TryHitTarget(GameObject hit)
    {
        if (!IsPlaying || hit == null) return false;
        foreach (var target in activeTargets)
            if (hit == target || hit.transform.IsChildOf(target.transform)) return scored.Add(target);
        return false;
    }
    public void BajarObjeto(GameObject hit) => TryHitTarget(hit);
}
