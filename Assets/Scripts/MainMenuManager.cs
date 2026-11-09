using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject optionsCanvas;
    [SerializeField] private DifficultySelector difficultySelector;
    readonly List<GameObject> screens = new List<GameObject>();
    readonly Stack<GameObject> history = new Stack<GameObject>();
    GameObject currentScreen;

    void Awake()
    {
        Register(mainMenuCanvas); Register(optionsCanvas);
        if (difficultySelector != null) Register(difficultySelector.Screen);
        var arcade = FindFirstObjectByType<ArcadeMenuController>(FindObjectsInactive.Include);
        var records = FindFirstObjectByType<ScoreboardUI>(FindObjectsInactive.Include);
        if (arcade != null) Register(arcade.arcadeCanvas);
        if (records != null) Register(records.leaderboardCanvas);
        if (mainMenuCanvas == null) Debug.LogWarning("MainMenuManager: asigna mainMenuCanvas en el Inspector.");
        ShowMainMenu();
    }

    void Register(GameObject screen)
    {
        if (screen != null && !screens.Contains(screen)) screens.Add(screen);
    }

    void SetScreen(GameObject screen)
    {
        Register(screen);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        // Deactivate the outgoing canvases before enabling the destination.
        foreach (var candidate in screens)
            if (candidate != null && candidate != screen) candidate.SetActive(false);
        currentScreen = screen;
        if (screen != null) screen.SetActive(true);
    }

    public void OpenScreen(GameObject screen)
    {
        if (screen == null || screen == currentScreen) return;
        if (currentScreen != null) history.Push(currentScreen);
        SetScreen(screen);
    }

    public void CloseScreen(GameObject screen)
    {
        if (screen == null || currentScreen != screen) return;
        GameObject previous = null;
        while (history.Count > 0 && previous == null) previous = history.Pop();
        SetScreen(previous != null ? previous : mainMenuCanvas);
    }

    public void Play()
    {
        if (difficultySelector != null) difficultySelector.Show();
        else Debug.LogWarning("MainMenuManager: difficultySelector no asignado.");
    }
    public void OpenOptions() => OpenScreen(optionsCanvas);
    public void CloseOptions() => CloseScreen(optionsCanvas);
    public void Quit() => Application.Quit();
    public void ShowMainMenu()
    {
        history.Clear();
        SetScreen(mainMenuCanvas);
    }
}
