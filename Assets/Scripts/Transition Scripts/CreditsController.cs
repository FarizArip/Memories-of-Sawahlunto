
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

    private void Start()
    {
        openingPanel.SetActive(true);
        creditsPanel.SetActive(false);

        StartCoroutine(PlayCredits());
    }

    private IEnumerator PlayCredits()
    {
        // Tampilkan pesan pembuka
        yield return new WaitForSecondsRealtime(openingDuration);

        // Persiapkan ukuran UI
        Canvas.ForceUpdateCanvases();

        openingPanel.SetActive(false);
        creditsPanel.SetActive(true);

        // while (true)
        // {
        //     Vector2 position = creditsContent.anchoredPosition;

        //     position.y += scrollSpeed * Time.unscaledDeltaTime;

        //     creditsContent.anchoredPosition = position;

        //     yield return null;

        //     // Periksa apakah bagian bawah CreditsContent
        //     // sudah melewati bagian atas Viewport.
        //     Vector3[] corners = new Vector3[4];

        //     creditsContent.GetWorldCorners(corners);

        //     float contentBottom = corners[0].y;
        //     float viewportTop = viewport.TransformPoint(
        //         new Vector3(0, viewport.rect.height, 0)
        //     ).y;

        //     if (contentBottom > viewportTop)
        //         break;
        // }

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
