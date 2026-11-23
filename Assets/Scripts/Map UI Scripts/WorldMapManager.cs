
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class WorldMapController : MonoBehaviour
{
    [Header("Map UI")]
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Input")]
    [SerializeField] private InputActionReference openMapAction;

    [Header("Scene Destination")]
    [SerializeField] private string map1SceneName = "Map1";
    [SerializeField] private string map2SceneName = "Map2";
    [SerializeField] private string map3SceneName = "Map3";
    [SerializeField] private string map4SceneName = "Map4";
    [SerializeField] private string HubSceneName = "Hub";

    [Header("Map Unlock UI")]
    [SerializeField] private GameObject map1Button;
    [SerializeField] private GameObject map1CompletedImage;

    [SerializeField] private GameObject map2Button;
    [SerializeField] private GameObject map2CompletedImage;

    [SerializeField] private GameObject map3Button;
    [SerializeField] private GameObject map3CompletedImage;

    [SerializeField] private GameObject map4Button;
    [SerializeField] private GameObject map4CompletedImage;


    [Header("Map Quest IDs")]
    [SerializeField] private string map1QuestID = "MAP_1";
    [SerializeField] private string map2QuestID = "MAP_2";
    [SerializeField] private string map3QuestID = "MAP_3";
    [SerializeField] private string map4QuestID = "MAP_4";

    public bool IsMapOpen { get; private set; }

    private void Awake()
    {
        // Peta tidak ditampilkan saat Hub pertama kali dibuka.
        if (mapPanel != null)
        {
            mapPanel.SetActive(false);
        }

        IsMapOpen = false;
    }

    private void OnEnable()
    {
        if (openMapAction != null &&
            openMapAction.action != null)
        {
            openMapAction.action.performed += OnOpenMapPerformed;
            openMapAction.action.Enable();
        }
        else
        {
            Debug.LogWarning(
                "Open Map Action belum dihubungkan pada WorldMapController.",
                this
            );
        }
    }

    private void OnDisable()
    {
        if (openMapAction != null &&
            openMapAction.action != null)
        {
            openMapAction.action.performed -= OnOpenMapPerformed;
            openMapAction.action.Disable();
        }

        // Pastikan kondisi Player dipulihkan jika controller dinonaktifkan.
        if (IsMapOpen)
        {
            if (mapPanel != null)
            {
                mapPanel.SetActive(false);
            }

            IsMapOpen = false;

            if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.SetWorldMapOpen(false);
            }

            if (playerMovement != null)
            {
                playerMovement.SetMovementEnabled(true);
            }
        }
    }

    private void OnOpenMapPerformed(
        InputAction.CallbackContext context)
    {
        // Jangan membuka peta ketika dialog NPC sedang berjalan.
        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }

        ToggleMap();
    }

    public void ToggleMap()
    {
        if (IsMapOpen)
        {
            CloseMap();
        }
        else
        {
            OpenMap();
        }
    }

    public void OpenMap()
    {
        if (mapPanel == null)
        {
            Debug.LogWarning("Map Panel belum dihubungkan.", this);
            return;
        }

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }

        // Perbarui status Button berdasarkan progress quest.
        RefreshMapButtons();

        mapPanel.SetActive(true);
        IsMapOpen = true;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetWorldMapOpen(true);
        }

        // Kunci pergerakan Player selama peta dibuka.
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }
    }

    public void CloseMap()
    {
        if (mapPanel != null)
        {
            mapPanel.SetActive(false);
        }

        IsMapOpen = false;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetWorldMapOpen(false);
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }
    }

    private void RefreshMapButtons()
    {
        QuestManager questManager = QuestManager.Instance;

        if (questManager == null)
        {
            Debug.LogWarning(
                "QuestManager tidak ditemukan. Status World Map tidak dapat diperbarui.",
                this
            );
        }

        RefreshSingleMap(
            questManager,
            map1QuestID,
            map1Button,
            map1CompletedImage
        );

        RefreshSingleMap(
            questManager,
            map2QuestID,
            map2Button,
            map2CompletedImage
        );

        RefreshSingleMap(
            questManager,
            map3QuestID,
            map3Button,
            map3CompletedImage
        );

        RefreshSingleMap(
            questManager,
            map4QuestID,
            map4Button,
            map4CompletedImage
        );
    }

    private void RefreshSingleMap(
    QuestManager questManager,
    string questID,
    GameObject mapButton,
    GameObject completedImage)
    {
        bool isCompleted = false;
        bool isAvailable = false;

        if (questManager != null &&
            !string.IsNullOrWhiteSpace(questID))
        {
            isCompleted = questManager.IsQuestCompleted(questID);

            isAvailable = questManager.IsQuestActive(questID)
                        && !isCompleted;
        }

        // Tampilkan Button jika quest sedang aktif.
        if (mapButton != null)
        {
            mapButton.SetActive(isAvailable);
        }

        // Tampilkan gambar jika quest sudah selesai.
        if (completedImage != null)
        {
            completedImage.SetActive(isCompleted);
        }
    }

    public void GoToMap1()
    {
        if (string.IsNullOrWhiteSpace(map1SceneName))
        {
            Debug.LogError("Nama Scene Map 1 belum diisi.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(map1SceneName))
        {
            Debug.LogError(
                "Scene '" + map1SceneName +
                "' tidak ditemukan atau belum dimasukkan ke Build Profiles.",
                this
            );

            return;
        }

        SceneManager.LoadScene(map1SceneName);
    }

    public void GoToMap2()
    {
        if (string.IsNullOrWhiteSpace(map2SceneName))
        {
            Debug.LogError("Nama Scene Map 2 belum diisi.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(map2SceneName))
        {
            Debug.LogError(
                "Scene '" + map2SceneName +
                "' tidak ditemukan atau belum dimasukkan ke Build Profiles.",
                this
            );

            return;
        }

        SceneManager.LoadScene(map2SceneName);
    }

    public void GoToMap3()
    {
        if (string.IsNullOrWhiteSpace(map3SceneName))
        {
            Debug.LogError("Nama Scene Map 3 belum diisi.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(map3SceneName))
        {
            Debug.LogError(
                "Scene '" + map3SceneName +
                "' tidak ditemukan atau belum dimasukkan ke Build Profiles.",
                this
            );

            return;
        }

        SceneManager.LoadScene(map3SceneName);
    }

    public void GoToMap4()
    {
        if (string.IsNullOrWhiteSpace(map4SceneName))
        {
            Debug.LogError("Nama Scene Map 4 belum diisi.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(map4SceneName))
        {
            Debug.LogError(
                "Scene '" + map4SceneName +
                "' tidak ditemukan atau belum dimasukkan ke Build Profiles.",
                this
            );

            return;
        }

        SceneManager.LoadScene(map4SceneName);
    }

    public void GoToHub()
    {
        if (string.IsNullOrWhiteSpace(HubSceneName))
        {
            Debug.LogError("Nama Scene Hub belum diisi.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(HubSceneName))
        {
            Debug.LogError(
                "Scene '" + HubSceneName +
                "' tidak ditemukan atau belum dimasukkan ke Build Profiles.",
                this
            );

            return;
        }

        SceneManager.LoadScene(HubSceneName);
    }



}
