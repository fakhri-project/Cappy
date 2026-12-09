using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenu : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private UnityEngine.UI.Image background;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private Color startColor = Color.white;
    [SerializeField] private Color endColor = Color.black;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float blinkSpeed = 1.5f;

    private bool starting;

    private void Start()
    {
        Time.timeScale = 1f;
        background.color = startColor;
    }

    private void Update()
    {
        if (starting || promptText == null) return;

        // Teks berdenyut pelan
        float wave = (Mathf.Sin(Time.unscaledTime * blinkSpeed) + 1f) * 0.5f;
        promptText.alpha = Mathf.Lerp(0.35f, 1f, wave);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (starting) return;
        starting = true;
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(gameSceneName);
        load.allowSceneActivation = false;

        float t = 0f;
        float textStart = promptText != null ? promptText.alpha : 1f;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / fadeDuration);

            background.color = Color.Lerp(startColor, endColor, k);
            if (promptText != null)
                promptText.alpha = Mathf.Lerp(textStart, 0f, k * 2f); // teks hilang duluan

            yield return null;
        }

        background.color = endColor;
        while (load.progress < 0.9f) yield return null;
        load.allowSceneActivation = true;
    }
}