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

    private DialogueData currentDialogue;
    private int currentIndex;
    private Action dialogueFinishedCallback;
    private PlayerInputActions inputActions;

    public bool IsDialogueActive { get; private set; }

    private void Awake()
    {
        Instance = this;

        inputActions = new PlayerInputActions();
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
        dialogueFinishedCallback = onFinished;
        IsDialogueActive = true;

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

        currentIndex++;

        if (currentIndex >= currentDialogue.dialogueLines.Length)
        {
            EndDialogue();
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
    }

    private void EndDialogue()
    {
        IsDialogueActive = false;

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