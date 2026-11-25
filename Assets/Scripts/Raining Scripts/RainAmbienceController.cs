
using UnityEngine;

public class RainAmbienceController : MonoBehaviour
{
    [Header("Rain Visual")]
    [SerializeField] private GameObject rainVisual;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    private bool isRaining;

    private void Awake()
    {
        // Hujan tidak aktif ketika scene pertama kali dimulai.
        if (rainVisual != null)
        {
            rainVisual.SetActive(false);
        }

        isRaining = false;
    }

    public void StartRain()
    {
        if (isRaining)
            return;

        isRaining = true;

        if (rainVisual != null)
        {
            rainVisual.SetActive(true);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLong(
                AudioManager.SoundType.RainAmbience,
                true
            );
        }
    }

    public void StopRain()
    {
        if (!isRaining)
            return;

        isRaining = false;

        if (rainVisual != null)
        {
            rainVisual.SetActive(false);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLong(
                AudioManager.SoundType.RainAmbience,
                false
            );
        }
    }

    private void OnDestroy()
    {
        // Pastikan ambience tidak tertinggal saat Map3 ditutup.
        StopRain();
    }

    private void LateUpdate()
    {
        if (!isRaining || cameraTransform == null || rainVisual == null)
            return;

        Vector3 cameraPosition = cameraTransform.position;

        rainVisual.transform.position = new Vector3(
            cameraPosition.x,
            cameraPosition.y,
            rainVisual.transform.position.z
        );
    }
}
