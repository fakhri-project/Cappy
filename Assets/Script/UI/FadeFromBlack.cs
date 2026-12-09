using System.Collections;
using UnityEngine;

public class FadeFromBlack : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private float duration = 1.5f;

    private IEnumerator Start()
    {
        group.alpha = 1f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = 1f - Mathf.Clamp01(t / duration);
            yield return null;
        }
        group.alpha = 0f;
        gameObject.SetActive(false);
    }
}