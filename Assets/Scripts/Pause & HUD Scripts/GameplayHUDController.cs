
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayHUDController : MonoBehaviour
{
    [Header("HUD References")]
    [SerializeField] private GameObject gameplayHUDCanvas;
    [SerializeField] private GameObject pauseHint;
    [SerializeField] private GameObject mapHint;

    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "Main Menu";

    [SerializeField] private string[] pauseOnlySceneNames =
    {
        "Prologue",
        "Credits"
    };

    [SerializeField] private string[] fullHUDSceneNames =
    {
        "Hub",
        "Map1",
        "Map2",
        "Map3",
        "Map4"
    };

    private bool sceneAllowsHUD;
    private bool isPhotoCameraOpen;
    private bool isWorldMapOpen;
    private bool isPhotoGalleryOpen;
    private bool isJournalOpen;
    private bool isEpilogueCutsceneActive;
    public static GameplayHUDController Instance { get; private set; }
    private bool isDialogueActive;
    private bool isStoryCutsceneActive;
    private bool isHiddenObjectActive;
    private bool isArrangeObjectActive;
    private bool isHazardActive;

    public bool IsQuestTrackerAllowed
    {
        get
        {
            bool epilogueCompleted =
                SaveManager.Instance != null &&
                SaveManager.Instance.CurrentData != null &&
                SaveManager.Instance.CurrentData.hasCompletedEpilogue;

            return sceneAllowsHUD &&
                SceneManager.GetActiveScene().name != "Credits" &&
                !epilogueCompleted &&
                !isDialogueActive &&
                !isStoryCutsceneActive &&
                !isJournalOpen &&
                !isWorldMapOpen &&
                !isPhotoGalleryOpen &&
                !isHiddenObjectActive &&
                !isArrangeObjectActive &&
                !isHazardActive;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (gameplayHUDCanvas != null)
            gameplayHUDCanvas.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void Start()
    {
        ApplySceneRules(SceneManager.GetActiveScene());
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reset status Epilogue ketika meninggalkan scene Hub.
        if (scene.name != "Hub")
        {
            isEpilogueCutsceneActive = false;
        }

        ApplySceneRules(scene);
    }

    private void ApplySceneRules(Scene scene)
    {
        string sceneName = scene.name;

        bool isPauseOnlyScene =
            IsSceneInList(sceneName, pauseOnlySceneNames);

        bool isFullHUDScene =
            IsSceneInList(sceneName, fullHUDSceneNames);

        if (sceneName == mainMenuSceneName)
        {
            sceneAllowsHUD = false;

            if (pauseHint != null)
                pauseHint.SetActive(false);

            if (mapHint != null)
                mapHint.SetActive(false);
        }
        else if (isPauseOnlyScene)
        {
            sceneAllowsHUD = true;

            if (pauseHint != null)
                pauseHint.SetActive(true);

            if (mapHint != null)
                mapHint.SetActive(false);
        }
        else if (isFullHUDScene)
        {
            sceneAllowsHUD = true;

            if (pauseHint != null)
                pauseHint.SetActive(true);

            if (mapHint != null)
                mapHint.SetActive(true);
        }
        else
        {
            sceneAllowsHUD = false;

            if (pauseHint != null)
                pauseHint.SetActive(false);

            if (mapHint != null)
                mapHint.SetActive(false);
        }

        RefreshHUD();
    }

    private bool IsSceneInList(string sceneName, string[] sceneNames)
    {
        foreach (string item in sceneNames)
        {
            if (item == sceneName)
                return true;
        }

        return false;
    }

    private void RefreshHUD()
    {
        if (gameplayHUDCanvas != null)
        {
            gameplayHUDCanvas.SetActive(
                sceneAllowsHUD &&
                !isPhotoCameraOpen
            );
        }

        if (mapHint != null)
        {
            mapHint.SetActive(
                sceneAllowsHUD &&
                !isPhotoCameraOpen &&
                !isWorldMapOpen &&
                !isEpilogueCutsceneActive &&
                IsCurrentSceneFullHUD()
            );
        }
    }

    public void SetPhotoCameraOpen(bool isOpen)
    {
        isPhotoCameraOpen = isOpen;
        RefreshHUD();
    }

    private bool IsCurrentSceneFullHUD()
    {
        return IsSceneInList(
            SceneManager.GetActiveScene().name,
            fullHUDSceneNames
        );
    }

    public void SetWorldMapOpen(bool isOpen)
    {
        isWorldMapOpen = isOpen;
        RefreshHUD();
    }

    public void SetPhotoGalleryOpen(bool isOpen)
    {
        isPhotoGalleryOpen = isOpen;
    }

    public void SetMapHintVisible(bool isVisible)
    {
        if (mapHint != null)
        {
            mapHint.SetActive(isVisible);
        }
    }

    public void SetEpilogueCutsceneActive(bool isActive)
    {
        isEpilogueCutsceneActive = isActive;
        RefreshHUD();
    }

    public void SetDialogueActive(bool isActive)
    {
        isDialogueActive = isActive;
    }

    public void SetStoryCutsceneActive(bool isActive)
    {
        isStoryCutsceneActive = isActive;
    }

    public void SetJournalOpen(bool isOpen)
    {
        isJournalOpen = isOpen;
    }

    public void SetHiddenObjectActive(bool isActive)
    {
        isHiddenObjectActive = isActive;
    }

    public void SetArrangeObjectActive(bool isActive)
    {
        isArrangeObjectActive = isActive;
    }

    public void SetHazardActive(bool isActive)
    {
        isHazardActive = isActive;
    }

    public void ToggleMap()
    {
        WorldMapController target = FindFirstObjectByType<WorldMapController>();

        if (target != null)
        {
            target.ToggleMap();
        }
        else
        {
            Debug.LogWarning("WorldMapController not found in the current scene.");
        }
    }
}
