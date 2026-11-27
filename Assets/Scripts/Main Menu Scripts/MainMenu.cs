using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string gameSceneName = "GameScene";

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenCredits()
    {
        CreditsController.SkipOpeningOnNextLoad = true;

        SceneManager.LoadScene("Credits");
    }

    public void OpenSettings()
    {
        SettingsAudioController settingsController =
            FindFirstObjectByType<SettingsAudioController>();

        if (settingsController != null)
        {
            settingsController.OpenSettings();
        }
        else
        {
            Debug.LogWarning("SettingsAudioController tidak ditemukan!");
        }
    }
}