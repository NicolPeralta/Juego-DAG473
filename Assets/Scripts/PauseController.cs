using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{

    public GameObject pauseCanvas;
    public GameObject optionsCanvas;
    public bool pauseAudio = false;
    public string mainMenuSceneName = "MainMenu";

    private bool isPaused = false;
    private GameManager gameManager;

    void Awake()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        ConfigureMenuCanvas(pauseCanvas, 100);
        ConfigureMenuCanvas(optionsCanvas, 110);
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        if (optionsCanvas != null) optionsCanvas.SetActive(false);
    }

    static void ConfigureMenuCanvas(GameObject panel, int order)
    {
        if (panel == null) return;
        var canvas = panel.GetComponent<Canvas>();
        if (canvas == null) return;
        canvas.overrideSorting = true;
        canvas.sortingOrder = order;
    }

    void Update()
    {
        bool toggle = false;

        if (Keyboard.current != null)
        {
            var kb = Keyboard.current;
            if (kb.escapeKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
                toggle = true;
        }

        if (toggle) TogglePause();
    }

    public void TogglePause()
    {
        if (gameManager != null && gameManager.IsEnding) return;
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (gameManager != null && gameManager.IsEnding) return;
        if (isPaused) return;
        isPaused = true;

        if (pauseCanvas != null) pauseCanvas.SetActive(true);
        if (optionsCanvas != null) optionsCanvas.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pauseAudio) AudioListener.pause = true;
    }

    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;

        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        if (optionsCanvas != null) optionsCanvas.SetActive(false);

        Time.timeScale = 1f;

        if (pauseAudio) AudioListener.pause = false;
    }

    public void OnButton_OpenOptions()
    {
        if (!isPaused)
        {
            Pause();
        }

        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        if (optionsCanvas != null) optionsCanvas.SetActive(true);
    }

    public void OnButton_CloseOptions()
    {
        if (optionsCanvas != null) optionsCanvas.SetActive(false);
        if (pauseCanvas != null) pauseCanvas.SetActive(true);
    }

    public void OnButton_Resume() => Resume();

    public void OnButton_Quit()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
        else
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}   
