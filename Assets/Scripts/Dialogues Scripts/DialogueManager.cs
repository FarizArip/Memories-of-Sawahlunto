using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public static event Action OnDialogueFinished;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Mini Cutscene UI")]
    [SerializeField] private GameObject miniCutscenePanel;
    [SerializeField] private Image miniCutsceneImage;

    [Header("Typewriter")]
    [SerializeField] private TypewriterEffect typewriterEffect;

    private DialogueData currentDialogue;
    private int currentIndex;
    private Action dialogueFinishedCallback;
    private PlayerInputActions inputActions;
    private bool isAfterDialogueCutsceneActive;

    public bool IsDialogueActive { get; private set; }

    private void Awake()
    {
        Instance = this;

        inputActions = new PlayerInputActions();

        if (miniCutscenePanel != null)
            miniCutscenePanel.SetActive(false);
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

    private void Start()
    {
        dialoguePanel.SetActive(false);
    }

    private void OnNextPerformed(InputAction.CallbackContext context)
    {
        if (!IsDialogueActive)
            return;

        NextDialogue();
    }

    public void StartDialogue(DialogueData dialogueData, Action onFinished = null)
    {
        if (dialogueData == null ||
            dialogueData.dialogueLines == null ||
            dialogueData.dialogueLines.Length == 0)
        {
            return;
        }

        currentDialogue = dialogueData;
        currentIndex = 0;

        isAfterDialogueCutsceneActive = false;

        if (miniCutscenePanel != null)
        {
            miniCutscenePanel.SetActive(false);
        }   
        
        dialogueFinishedCallback = onFinished;

        IsDialogueActive = true;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetDialogueActive(true);
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }

        dialoguePanel.SetActive(true);

        ShowCurrentLine();
    }

    public void NextDialogue()
    {
        if (!IsDialogueActive)
            return;

        // Jika sedang menampilkan gambar setelah dialog,
        // Next akan berpindah ke gambar berikutnya atau menutup dialog.
        
        if (typewriterEffect != null && typewriterEffect.Skip())
        return;
        
        if (isAfterDialogueCutsceneActive)
        {
            ShowNextAfterDialogueCutscene();
            return;
        }

        currentIndex++;

        if (currentIndex >= currentDialogue.dialogueLines.Length)
        {
            ShowAfterDialogueCutscenes();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        DialogueLine line =
            currentDialogue.dialogueLines[currentIndex];

        // Nama
        if (string.IsNullOrEmpty(line.speakerName))
        {
            nameText.text = currentDialogue.defaultSpeakerName;
        }
        else
        {
            nameText.text = line.speakerName;
        }

        // Portrait
        Sprite portrait = line.portrait;

        if (portrait == null)
        {
            portrait = currentDialogue.defaultPortrait;
        }

        if (portrait != null)
        {
            portraitImage.sprite = portrait;
            portraitImage.enabled = true;
        }
        else
        {
            portraitImage.enabled = false;
        }

        // Dialog
        dialogueText.text = line.dialogueText;

        if (typewriterEffect != null)
        {
            typewriterEffect.Play(
                dialogueText,
                AudioManager.SoundType.DialogueTyping
            );
        }

        UpdateMiniCutsceneForCurrentLine();
    }

    private void UpdateMiniCutsceneForCurrentLine()
    {
        MiniCutsceneData activeCutscene = null;

        if (currentDialogue.miniCutscenes != null)
        {
            foreach (MiniCutsceneData cutscene
                    in currentDialogue.miniCutscenes)
            {
                if (cutscene == null)
                    continue;

                if (cutscene.displayMode !=
                    MiniCutsceneDisplayMode.DuringDialogue)
                    continue;

                if (currentIndex >= cutscene.startLineIndex &&
                    currentIndex <= cutscene.endLineIndex)
                {
                    activeCutscene = cutscene;
                    break;
                }
            }
        }

        if (activeCutscene != null)
        {
            if (miniCutscenePanel == null ||
                miniCutsceneImage == null)
            {
                Debug.LogWarning(
                    "Mini Cutscene UI belum dihubungkan.",
                    this
                );

                if (miniCutscenePanel != null)
                    miniCutscenePanel.SetActive(false);

                return;
            }

            miniCutsceneImage.sprite = activeCutscene.image;
            miniCutsceneImage.enabled = activeCutscene.image != null;

            miniCutscenePanel.SetActive(
                activeCutscene.image != null
            );
        }
        else
        {
            if (miniCutscenePanel != null)
                miniCutscenePanel.SetActive(false);
        }
    }

    private void ShowAfterDialogueCutscenes()
    {
        // Cari satu gambar yang ditampilkan setelah dialog.
        if (currentDialogue != null &&
            currentDialogue.miniCutscenes != null)
        {
            foreach (MiniCutsceneData cutscene
                    in currentDialogue.miniCutscenes)
            {
                if (cutscene == null ||
                    cutscene.displayMode !=
                    MiniCutsceneDisplayMode.AfterDialogue ||
                    cutscene.image == null)
                {
                    continue;
                }

                if (miniCutscenePanel == null ||
                    miniCutsceneImage == null)
                {
                    Debug.LogWarning(
                        "Mini Cutscene UI belum dihubungkan.",
                        this
                    );

                    EndDialogue();
                    return;
                }

                isAfterDialogueCutsceneActive = true;

                // Sembunyikan dialog NPC.
                dialoguePanel.SetActive(false);

                // Tampilkan gambar penutup.
                miniCutsceneImage.sprite = cutscene.image;
                miniCutsceneImage.enabled = true;

                miniCutscenePanel.SetActive(true);

                return;
            }
        }

        // Jika tidak ada gambar AfterDialogue,
        // dialog langsung diselesaikan seperti biasa.
        EndDialogue();
    }

    private void ShowNextAfterDialogueCutscene()
    {
        isAfterDialogueCutsceneActive = false;

        EndDialogue();
    }

    private void EndDialogue()
    {
        if (typewriterEffect != null)
        {
            typewriterEffect.StopAndShowAll();
        }

        if (miniCutscenePanel != null)
            miniCutscenePanel.SetActive(false);

        isAfterDialogueCutsceneActive = false;

        IsDialogueActive = false;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetDialogueActive(false);
        }

        dialoguePanel.SetActive(false);

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        OnDialogueFinished?.Invoke();

        Action finishedCallback = dialogueFinishedCallback;
        dialogueFinishedCallback = null;

        currentDialogue = null;
        currentIndex = 0;

        finishedCallback?.Invoke();
    }
}