using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Quit Game UI")]
    [SerializeField] private GameObject quitGamePanel;

    [System.Serializable]
    public class ButtonSpriteSet
    {
        public Sprite normal;
        public Sprite highlighted;
        public Sprite pressed;
    }

    [Header("Play Button")]
    [SerializeField] private UnityEngine.UI.Button playButton;
    [SerializeField] private ButtonSpriteSet mainSprites;
    [SerializeField] private ButtonSpriteSet continueSprites;

    private void Start()
    {
        if (quitGamePanel != null)
            quitGamePanel.SetActive(false);

        RefreshPlayButton();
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

    private void RefreshPlayButton()
    {
        bool prologueCompleted =
            SaveManager.Instance != null &&
            SaveManager.Instance.CurrentData != null &&
            SaveManager.Instance.CurrentData.hasCompletedPrologue;

        ButtonSpriteSet selectedSprites =
            prologueCompleted ? continueSprites : mainSprites;

        if (playButton == null)
            return;

        SpriteState spriteState = playButton.spriteState;

        spriteState.highlightedSprite = selectedSprites.highlighted;
        spriteState.pressedSprite = selectedSprites.pressed;

        playButton.spriteState = spriteState;

        UnityEngine.UI.Image buttonImage =
            playButton.GetComponent<UnityEngine.UI.Image>();

        if (buttonImage != null)
            buttonImage.sprite = selectedSprites.normal;
    }
}
