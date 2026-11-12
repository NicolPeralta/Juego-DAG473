using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ArcadeMenuController : MonoBehaviour
{
    [Header("Acceso: sustituye las referencias por tus propios controles")]
    public Button arcadeButton;
    public Image arcadeIcon;
    public Sprite lockedIcon, unlockedIcon;
    public TMP_Text arcadeText;
    public GameObject arcadeCanvas;
    public Button playButton, backButton;
    [Header("Valores y flechas (niños, cadencia, velocidad, visible, espera, movimiento, rondas)")]
    public TMP_Text[] values;
    public Button[] decreaseButtons, increaseButtons;
    [Header("Arcade infinito (independiente del número de rondas)")]
    public Button infiniteButton;
    public TMP_Text infiniteText;
    bool wired;

    void Start()
    {
        if (arcadeButton != null) arcadeButton.onClick.AddListener(Open);
        if (playButton != null) playButton.onClick.AddListener(Play);
        if (backButton != null) backButton.onClick.AddListener(Close);
        if (infiniteButton != null) infiniteButton.onClick.AddListener(ToggleInfinite);
        for (int i = 0; i < 7; i++)
        {
            int row = i;
            if (decreaseButtons != null && i < decreaseButtons.Length && decreaseButtons[i] != null)
                decreaseButtons[i].onClick.AddListener(() => Change(row, -1));
            if (increaseButtons != null && i < increaseButtons.Length && increaseButtons[i] != null)
                increaseButtons[i].onClick.AddListener(() => Change(row, 1));
        }
        wired = true;
        Close(); Refresh();
    }
    void OnEnable() { if (wired) Refresh(); }
    public void Refresh()
    {
        bool unlocked = GameProgress.ArcadeUnlocked;
        if (arcadeButton != null) arcadeButton.interactable = unlocked;
        if (arcadeText != null)
        {
            arcadeText.enableAutoSizing = true;
            arcadeText.overflowMode = TextOverflowModes.Ellipsis;
            arcadeText.text = unlocked ? "ARCADE" : "ARCADE BLOQUEADO\n51 PUNTOS";
        }
        if (arcadeIcon != null)
        {
            arcadeIcon.sprite = unlocked ? unlockedIcon : lockedIcon;
            arcadeIcon.enabled = arcadeIcon.sprite != null;
            arcadeIcon.raycastTarget = false;
        }
        if (infiniteText != null) infiniteText.text = GameSettings.ArcadeInfinite ? "INFINITO: SÍ" : "INFINITO: NO";
        string[] display = {
            GameSettings.ArcadeChildren.ToString(),
            GameSettings.ArcadeShotsPerSecond.ToString("0.0") + " / s",
            GameSettings.ArcadeProjectileSpeed.ToString("0") + " m/s",
            GameSettings.ArcadeVisibleTime.ToString("0.00") + " s",
            GameSettings.ArcadeInterval.ToString("0.00") + " s",
            GameSettings.ArcadeMovementSpeed.ToString("0"),
            GameSettings.ArcadeInfinite ? "Sin límite" : GameSettings.ArcadeRounds.ToString()
        };
        int[] current = { GameSettings.ArcadeChildren, GameSettings.ArcadeShotsPerSecond, GameSettings.ArcadeProjectileSpeed,
            Mathf.RoundToInt(GameSettings.ArcadeVisibleTime * 4), Mathf.RoundToInt(GameSettings.ArcadeInterval * 4),
            GameSettings.ArcadeMovementSpeed, GameSettings.ArcadeRounds };
        int[] min = { 1, 1, 10, 2, 1, 2, 1 }, max = { 6, 10, 60, 24, 12, 12, int.MaxValue };
        for (int i = 0; i < display.Length; i++)
        {
            if (values != null && i < values.Length && values[i] != null) values[i].text = display[i];
            if (decreaseButtons != null && i < decreaseButtons.Length && decreaseButtons[i] != null) decreaseButtons[i].interactable = current[i] > min[i] && (i != 6 || !GameSettings.ArcadeInfinite);
            if (increaseButtons != null && i < increaseButtons.Length && increaseButtons[i] != null) increaseButtons[i].interactable = current[i] < max[i] && (i != 6 || !GameSettings.ArcadeInfinite);
        }
    }
    public void Change(int row, int direction)
    {
        int step = direction < 0 ? -1 : 1;
        switch (row)
        {
            case 0: GameSettings.ArcadeChildren = Mathf.Clamp(GameSettings.ArcadeChildren + step, 1, 6); break;
            case 1: GameSettings.ArcadeShotsPerSecond = Mathf.Clamp(GameSettings.ArcadeShotsPerSecond + step, 1, 10); break;
            case 2: GameSettings.ArcadeProjectileSpeed = Mathf.Clamp(GameSettings.ArcadeProjectileSpeed + step * 5, 10, 60); break;
            case 3: GameSettings.ArcadeVisibleTime = Mathf.Clamp(GameSettings.ArcadeVisibleTime + step * .25f, .5f, 6); break;
            case 4: GameSettings.ArcadeInterval = Mathf.Clamp(GameSettings.ArcadeInterval + step * .25f, .25f, 3); break;
            case 5: GameSettings.ArcadeMovementSpeed = Mathf.Clamp(GameSettings.ArcadeMovementSpeed + step, 2, 12); break;
            case 6:
                if (!GameSettings.ArcadeInfinite)
                    GameSettings.ArcadeRounds = (int)System.Math.Max(1L, System.Math.Min(int.MaxValue, (long)GameSettings.ArcadeRounds + step));
                break;
        }
        Refresh();
    }
    public void ToggleInfinite()
    {
        GameSettings.ArcadeInfinite = !GameSettings.ArcadeInfinite;
        Refresh();
    }
    public void Open()
    {
        Refresh();
        if (!GameProgress.ArcadeUnlocked || arcadeCanvas == null) return;
        var menu = FindFirstObjectByType<MainMenuManager>(FindObjectsInactive.Include);
        if (menu != null) menu.OpenScreen(arcadeCanvas);
        else arcadeCanvas.SetActive(true);
    }
    public void Close()
    {
        var menu = FindFirstObjectByType<MainMenuManager>(FindObjectsInactive.Include);
        if (menu != null) menu.CloseScreen(arcadeCanvas);
        else if (arcadeCanvas != null) arcadeCanvas.SetActive(false);
    }
    public void Play()
    {
        if (!GameProgress.ArcadeUnlocked) return;
        GameSettings.ApplyDifficulty(GameSettings.Difficulty.Arcade);
        Time.timeScale = 1;
        AudioListener.pause = false;
        SceneManager.LoadScene(GameSettings.GameSceneName);
    }
}
