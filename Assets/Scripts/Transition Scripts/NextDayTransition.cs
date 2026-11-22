
using System.Collections;
using UnityEngine;
using TMPro;

public class HubDayTransitionController : MonoBehaviour
{
    [Header("Transition References")]
    [SerializeField] private ScreenFader screenFader;

    [Header("Player Respawn")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform daySpawnPoint;
    [SerializeField] private CameraFollow cameraFollow;

    [Header("Day Transition UI")]
    [SerializeField] private GameObject dayTransitionPanel;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private CanvasGroup dayTransitionGroup;

    [Header("Duration Settings")]
    [SerializeField, Min(0f)]
    private float textFadeDuration = 0.5f;

    [SerializeField, Min(0f)]
    private float textStayDuration = 2f;

    private bool isPlaying = false;

    private void Awake()
    {
        if (dayTransitionPanel != null)
            dayTransitionPanel.SetActive(false);
        
        if (dayTransitionGroup != null)
            dayTransitionGroup.alpha = 0f;
    }

    public void PlayDayTransition()
    {
        if (isPlaying)
            return;

        if (screenFader == null ||
            dayTransitionPanel == null ||
            dayText == null || dayTransitionGroup == null || playerTransform == null || daySpawnPoint == null)
        {
            Debug.LogWarning(
                "NextDayTransition: Referensi belum lengkap!",
                this
            );
            return;
        }

        isPlaying = true;

        screenFader.PlayTransition(
        // Ketika layar sudah hitam.
        () =>
        {
            // Pindahkan Rian ke titik awal Hub.
            playerTransform.SetPositionAndRotation(
                daySpawnPoint.position,
                daySpawnPoint.rotation
            );

            // Sesuaikan posisi kamera dengan posisi baru Rian.
            if (cameraFollow != null)
            {
                cameraFollow.SnapToPosition(
                    daySpawnPoint.position
                );
            }

            // Tampilkan tulisan pergantian hari.
            dayTransitionPanel.SetActive(true);
            dayTransitionGroup.alpha = 0f;

            StartCoroutine(DayTextRoutine());
        },

        // Sebelum layar kembali terlihat.
        () =>
        {
            dayTransitionGroup.alpha = 0f;
            dayTransitionPanel.SetActive(false);
        },

        // Total waktu layar tetap hitam.
        (textFadeDuration * 2f) + textStayDuration,

        // Setelah seluruh transisi selesai.
        () =>
        {
            isPlaying = false;
        }
    );
    }

    private IEnumerator DayTextRoutine()
    {
        // Fade In.
        yield return FadeText(0f, 1f);

        // Teks terlihat jelas selama beberapa detik.
        if (textStayDuration > 0f)
        {
            yield return new WaitForSecondsRealtime(
                textStayDuration
            );
        }

        // Fade Out.
        yield return FadeText(1f, 0f);
    }

    private IEnumerator FadeText(float start, float end)
    {
        if (textFadeDuration <= 0f)
        {
            dayTransitionGroup.alpha = end;
            yield break;
        }

        float elapsed = 0f;

        dayTransitionGroup.alpha = start;

        while (elapsed < textFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / textFadeDuration
            );

            dayTransitionGroup.alpha = Mathf.Lerp(
                start,
                end,
                progress
            );

            yield return null;
        }

        dayTransitionGroup.alpha = end;
    }
}
