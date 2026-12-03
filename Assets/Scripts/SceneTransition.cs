using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    public static bool IsTransitioning { get; private set; }
    static SceneTransition instance;
    CanvasGroup veil;
    public static void Load(string scene)
    {
        if (IsTransitioning || string.IsNullOrEmpty(scene)) return;
        if (instance == null)
        {
            var root = new GameObject("Transición entre escenas");
            instance = root.AddComponent<SceneTransition>();
            DontDestroyOnLoad(root);
        }
        instance.StartCoroutine(instance.ChangeScene(scene));
    }
    void Awake()
    {
        var panel = new GameObject("Fundido", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        panel.transform.SetParent(transform, false);
        var canvas = panel.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32760;
        veil = panel.GetComponent<CanvasGroup>(); veil.alpha = 0; veil.blocksRaycasts = false;
        var image = new GameObject("Color", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(panel.transform, false); image.color = new Color(.025f, .012f, .035f, 1);
        image.rectTransform.anchorMin = Vector2.zero; image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
    }
    IEnumerator Fade(float from, float to, float duration)
    {
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            veil.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t / duration));
            yield return null;
        }
        veil.alpha = to;
    }
    IEnumerator ChangeScene(string scene)
    {
        IsTransitioning = true; veil.blocksRaycasts = true;
        yield return Fade(0, 1, .25f);
        Time.timeScale = 1; AudioListener.pause = false;
        var operation = SceneManager.LoadSceneAsync(scene);
        if (operation != null) yield return operation;
        yield return null;
        yield return Fade(1, 0, .4f);
        veil.blocksRaycasts = false; IsTransitioning = false;
    }
    void OnDestroy() { if (instance == this) { instance = null; IsTransitioning = false; } }
}
