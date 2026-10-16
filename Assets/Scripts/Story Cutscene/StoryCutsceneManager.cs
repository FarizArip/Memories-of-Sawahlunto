using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class StoryCutsceneManager : MonoBehaviour
{
    public static StoryCutsceneManager Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject cutscenePanel;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Story")]
    [SerializeField] private StoryImageDatabase storyImageDatabase;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Automatic Cutscene")]
    [SerializeField] private bool playCutsceneOnStart = false;
    [SerializeField] private string autoPlayCutsceneID = "Intro_Prologue";

    
    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName = "Map1";


    private PlayerInputActions inputActions;

    private StoryCutsceneData currentCutscene;
    private int currentLineIndex;

    public bool IsCutsceneActive { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        inputActions = new PlayerInputActions();

        if (storyImageDatabase != null)
        {
            storyImageDatabase.Initialize();
        }

        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Next.performed += OnNextPerformed;
    }

    private void OnDisable()
    {
        inputActions.Player.Next.performed -= OnNextPerformed;
        inputActions.Player.Disable();
    }

    private void OnNextPerformed(InputAction.CallbackContext context)
    {
        if (!IsCutsceneActive)
            return;

        NextLine();
    }

    private void Start()
    {
        if (playCutsceneOnStart &&
            !string.IsNullOrWhiteSpace(autoPlayCutsceneID))
        {
            StartCutscene(autoPlayCutsceneID);
        }
    }

    public void StartCutscene(string cutsceneID)
    {
        if (IsCutsceneActive)
            return;

        if (string.IsNullOrWhiteSpace(cutsceneID))
        {
            Debug.LogWarning(
                "StoryCutsceneManager: Cutscene ID kosong."
            );

            return;
        }

        string resourcePath = "StoryCutscenes/" + cutsceneID;

        TextAsset jsonFile =
            Resources.Load<TextAsset>(resourcePath);

        if (jsonFile == null)
        {
            Debug.LogWarning(
                $"StoryCutsceneManager: Tidak menemukan cutscene '{cutsceneID}' " +
                $"di Resources/StoryCutscenes/."
            );

            return;
        }

        StoryCutsceneData cutsceneData =
            JsonUtility.FromJson<StoryCutsceneData>(
                jsonFile.text
            );

        if (cutsceneData == null ||
            cutsceneData.lines == null ||
            cutsceneData.lines.Length == 0)
        {
            Debug.LogWarning(
                $"StoryCutsceneManager: Cutscene '{cutsceneID}' kosong atau JSON tidak valid."
            );

            return;
        }

        currentCutscene = cutsceneData;
        currentLineIndex = 0;
        IsCutsceneActive = true;

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }

        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(true);
        }

        ShowCurrentLine();
    }

    public void NextLine()
    {
        if (!IsCutsceneActive)
            return;

        currentLineIndex++;

        if (currentLineIndex >= currentCutscene.lines.Length)
        {
            EndCutscene();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        StoryCutsceneLineData line =
            currentCutscene.lines[currentLineIndex];

        if (nameText != null)
        {
            nameText.text = line.speaker;
        }

        if (dialogueText != null)
        {
            dialogueText.text = line.text;
        }

        if (backgroundImage != null &&
            storyImageDatabase != null)
        {
            if (!string.IsNullOrWhiteSpace(line.background))
            {
                Sprite sprite =
                    storyImageDatabase.GetSprite(
                        line.background
                    );

                if (sprite != null)
                {
                    backgroundImage.sprite = sprite;
                    backgroundImage.enabled = true;
                }
            }
        }
    }

    public void EndCutscene()
    {
        IsCutsceneActive = false;

        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }

        if (!string.IsNullOrWhiteSpace(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        currentCutscene = null;
        currentLineIndex = 0;
    }
}