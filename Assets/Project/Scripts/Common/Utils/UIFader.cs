using System.Collections;
using UnityEngine;

public static class UIFader {
    public static IEnumerator Fade(CanvasGroup group, float from, float to, float duration) {
        if (group == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration) {
            elapsed += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        group.alpha = to;
    }

    public static Coroutine PlayFade(MonoBehaviour host, CanvasGroup group, float from, float to, float duration) {
        if (host == null || group == null) return null;
        return host.StartCoroutine(Fade(group, from, to, duration));
    }
}