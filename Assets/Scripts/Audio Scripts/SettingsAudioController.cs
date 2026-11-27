
using UnityEngine;
using UnityEngine.UI;

public class SettingsAudioController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider masterVolumeSlider;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;

    private const string VolumeKey = "MasterVolume";

    private void Start()
    {
        // Ambil volume yang tersimpan
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);

        // Atur slider sesuai volume tersimpan
        masterVolumeSlider.value = savedVolume;

        // Terapkan volume ke seluruh game
        AudioListener.volume = savedVolume;

        // Hubungkan perubahan slider
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;

        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        }
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }
}
