using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreboardUI : MonoBehaviour
{
    [Header("Tablero del menú de opciones")]
    public Button openButton, closeButton, clearButton;
    public GameObject leaderboardCanvas;
    public TMP_Text leaderboardText;
    [Header("Nombre al finalizar")]
    public GameObject nameCanvas;
    public TMP_InputField nameInput;
    public TMP_Text resultText, nameError;
    public Button saveButton;
    [Header("Finalizar arcade infinito desde pausa u opciones")]
    public Button finishArcadeButton;
    public Button finishArcadeOptionsButton;
    int pendingScore;
    string pendingMode;
    bool submitted, waiting;

    void Start()
    {
        if (openButton != null) openButton.onClick.AddListener(Open);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
        if (clearButton != null) clearButton.onClick.AddListener(Clear);
        if (saveButton != null) saveButton.onClick.AddListener(Save);
        ConfigureFinishButton(finishArcadeButton);
        ConfigureFinishButton(finishArcadeOptionsButton);
        if (leaderboardCanvas != null) leaderboardCanvas.SetActive(false);
        if (nameCanvas != null) nameCanvas.SetActive(false);
    }
    void ConfigureFinishButton(Button button)
    {
        if (button == null) return;
        button.gameObject.SetActive(GameSettings.IsArcade && GameSettings.ArcadeInfinite);
        button.onClick.AddListener(FinishInfinite);
    }
    public void FinishInfinite()
    {
        if (GameSettings.IsArcade && GameSettings.ArcadeInfinite)
            FindFirstObjectByType<GameManager>()?.FinishGame();
    }
    public void Open()
    {
        Refresh();
        var menu = FindFirstObjectByType<MainMenuManager>(FindObjectsInactive.Include);
        if (menu != null) menu.OpenScreen(leaderboardCanvas);
        else if (leaderboardCanvas != null) leaderboardCanvas.SetActive(true);
    }
    public void Close()
    {
        var menu = FindFirstObjectByType<MainMenuManager>(FindObjectsInactive.Include);
        if (menu != null) menu.CloseScreen(leaderboardCanvas);
        else if (leaderboardCanvas != null) leaderboardCanvas.SetActive(false);
    }
    public void Clear() { GameProgress.ClearRecords(); Refresh(); }
    public void Refresh()
    {
        if (leaderboardText == null) return;
        leaderboardText.richText = false;
        var records = GameProgress.TopFive();
        if (records.Count == 0) { leaderboardText.text = "Todavía no hay puntajes guardados."; return; }
        var text = new StringBuilder();
        for (int i = 0; i < records.Count; i++)
        {
            var r = records[i];
            text.AppendLine($"{i + 1}.  {r.name}   —   {r.points} puntos   ·   {r.mode}");
            text.AppendLine();
        }
        leaderboardText.text = text.ToString();
    }
    public void ShowName(int score)
    {
        pendingScore = score; pendingMode = GameSettings.DifficultyName;
        submitted = false; waiting = true;
        GameProgress.UnlockForScore(score);
        if (resultText != null) resultText.text = $"{score} puntos · {pendingMode}" + (score > 50 ? "\n¡Modo arcade desbloqueado!" : "");
        if (nameError != null) nameError.text = "";
        if (saveButton != null) saveButton.interactable = true;
        if (finishArcadeButton != null) finishArcadeButton.gameObject.SetActive(false);
        if (finishArcadeOptionsButton != null) finishArcadeOptionsButton.gameObject.SetActive(false);
        if (nameCanvas != null) nameCanvas.SetActive(true);
        Time.timeScale = 0;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        if (nameInput != null) { nameInput.text = ""; nameInput.ActivateInputField(); }
    }
    public void Save()
    {
        if (!waiting || submitted) return;
        string playerName = nameInput != null ? nameInput.text.Trim() : "";
        if (playerName.Length == 0)
        {
            if (nameError != null) nameError.text = "Escribe tu nombre para guardar.";
            return;
        }
        submitted = true;
        if (saveButton != null) saveButton.interactable = false;
        GameProgress.SaveScore(playerName, pendingScore, pendingMode);
        Time.timeScale = 1; AudioListener.pause = false;
        SceneManager.LoadScene("MainMenu");
    }
}
