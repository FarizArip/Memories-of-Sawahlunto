
using System;
using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private CanvasGroup fadeGroup;

    [SerializeField, Min(0f)]
    private float fadeDuration = 0.5f;

    [SerializeField, Min(0f)]
    private float blackDuration = 0.2f;
    public float TransitionDuration => fadeDuration;
    public float BlackDuration => blackDuration;

    private bool isTransitioning = false;

    private void Awake()
    {
        if (fadeGroup == null)
        {
            Debug.LogWarning(
                "CanvasGroup belum dihubungkan!",
                this
            );
            return;
        }

        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
        fadeGroup.interactable = false;
    }

    public void PlayTransition(
    Action onScreenCovered,
    Action beforeFadeIn = null,
    float? holdDuration = null,
    Action onTransitionComplete = null)
    {
        if (isTransitioning)
            return;

        if (fadeGroup == null)
            return;

        StartCoroutine(
            TransitionRoutine(
                onScreenCovered,
                beforeFadeIn,
                holdDuration ?? blackDuration,
                onTransitionComplete
            )
        );
    }

    private IEnumerator TransitionRoutine(
    Action onScreenCovered,
    Action beforeFadeIn,
    float holdDuration,
    Action onTransitionComplete)
    {
        isTransitioning = true;

        // Mencegah interaksi UI ketika layar sedang fade.
        fadeGroup.blocksRaycasts = true;

        // Fade Out: layar menjadi hitam.
        yield return Fade(0f, 1f);

        // Menjalankan teleportasi ketika layar sudah hitam.
        onScreenCovered?.Invoke();

        // Jeda singkat ketika layar tetap hitam.
        yield return new WaitForSecondsRealtime(
            holdDuration
        );

        // Menjalankan callback sebelum layar kembali terlihat.
        beforeFadeIn?.Invoke();

        // Fade In: layar kembali terlihat.
        yield return Fade(1f, 0f);

        fadeGroup.blocksRaycasts = false;

        isTransitioning = false;

        onTransitionComplete?.Invoke();
    }

    private IEnumerator Fade(float start, float end)
    {
        if (fadeDuration <= 0f)
        {
            fadeGroup.alpha = end;
            yield break;
        }

        float elapsed = 0f;

        fadeGroup.alpha = start;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            fadeGroup.alpha = Mathf.Lerp(
                start,
                end,
                progress
            );

            yield return null;
        }

        fadeGroup.alpha = end;
    }
}
