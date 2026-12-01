using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Quit Game UI")]
    [SerializeField] private GameObject quitGamePanel;

    [Header("Reset Progress UI")]
    [SerializeField] private GameObject resetProgressPanel;

    private void Start()
    {
        if (quitGamePanel != null)
            quitGamePanel.SetActive(false);
        
        if (resetProgressPanel != null)
        resetProgressPanel.SetActive(false);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenQuitPanel()
    {
        if (quitGamePanel != null)
            quitGamePanel.SetActive(true);
    }

    public void CloseQuitPanel()
    {
        if (quitGamePanel != null)
            quitGamePanel.SetActive(false);
    }

    public void OpenResetProgressPanel()
    {
        if (resetProgressPanel != null)
            resetProgressPanel.SetActive(true);
    }

    public void CloseResetProgressPanel()
    {
        if (resetProgressPanel != null)
            resetProgressPanel.SetActive(false);
    }

    public void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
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
