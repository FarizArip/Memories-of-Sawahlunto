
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
    [SerializeField] private string HubSceneName = "Hub";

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

        mapPanel.SetActive(true);
        IsMapOpen = true;

        // Kunci pergerakan Player selama peta dibuka.
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }
    }

    public void CloseMap()
    {
        Debug.Log(
            $"CloseMap terpanggil | ID: {GetInstanceID()}",
            this
        );
        
        if (mapPanel != null)
        {
            mapPanel.SetActive(false);
        }

        IsMapOpen = false;

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }
    }

    public void GoToMap1()
    {
        Debug.Log(
            $"GoToMap1 terpanggil | ID: {GetInstanceID()} | IsMapOpen: {IsMapOpen}",
            this
        );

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
        Debug.Log(
            $"GoToMap2 terpanggil | ID: {GetInstanceID()} | IsMapOpen: {IsMapOpen}",
            this
        );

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

    public void GoToHub()
    {
        Debug.Log(
            $"GoToHub terpanggil | ID: {GetInstanceID()} | IsMapOpen: {IsMapOpen}",
            this
        );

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
