
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject openingPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform creditsContent;

    [Header("Timing")]
    [SerializeField] private float openingDuration = 4f;
    [SerializeField] private float scrollSpeed = 50f;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "Main Menu";

    public static bool SkipOpeningOnNextLoad;

    private void Start()
    {
        bool skipOpening = SkipOpeningOnNextLoad;

        // Reset agar tidak terbawa ke kunjungan Credits berikutnya.
        SkipOpeningOnNextLoad = false;

        openingPanel.SetActive(!skipOpening);
        creditsPanel.SetActive(skipOpening);

        StartCoroutine(PlayCredits(skipOpening));
    }

    private IEnumerator PlayCredits(bool skipOpening)
    {
        if (!skipOpening)
        {
            // Tampilkan pesan pembuka
            yield return new WaitForSecondsRealtime(openingDuration);

            // Persiapkan ukuran UI
            Canvas.ForceUpdateCanvases();

            openingPanel.SetActive(false);
            creditsPanel.SetActive(true);
        }
        else
        {
            Canvas.ForceUpdateCanvases();
        }

        Vector3[] contentCorners = new Vector3[4];
        Vector3[] viewportCorners = new Vector3[4];

        while (true)
        {
            Vector2 position = creditsContent.anchoredPosition;

            position.y += scrollSpeed * Time.unscaledDeltaTime;

            creditsContent.anchoredPosition = position;

            // Ambil posisi aktual CreditsContent dan Viewport
            creditsContent.GetWorldCorners(contentCorners);
            viewport.GetWorldCorners(viewportCorners);

            float contentBottom = contentCorners[0].y;
            float viewportTop = viewportCorners[1].y;

            // Langsung hentikan scroll jika seluruh konten sudah lewat
            if (contentBottom >= viewportTop)
                break;

            yield return null;
        }

        // Langsung pindah scene tanpa jeda tambahan
        SceneManager.LoadScene(mainMenuSceneName);

        // Kembali ke Main Menu
        // SceneManager.LoadScene(mainMenuSceneName);
    }
}
