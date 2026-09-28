using System.Collections;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    [Header("Puzzle UI")]
    [SerializeField] private GameObject puzzlePanel;
    [SerializeField] private GameObject puzzleContent;
    [SerializeField] private GameObject puzzleCompletePanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Puzzle")]
    [SerializeField] private int totalObjects = 3;
    [SerializeField] private float completeDelay = 3f;

    private int correctObjects;
    private bool puzzleActive;

    private PuzzleInteractable currentPuzzle;

    public bool IsPuzzleActive => puzzleActive;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        puzzlePanel.SetActive(false);
        puzzleCompletePanel.SetActive(false);
    }

    public void StartPuzzle(PuzzleInteractable puzzle)
    {
        if (puzzleActive)
            return;

        puzzleActive = true;
        correctObjects = 0;
        currentPuzzle = puzzle;

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }

        puzzlePanel.SetActive(true);
        puzzleContent.SetActive(true);
        puzzleCompletePanel.SetActive(false);
    }

    public void RegisterCorrectPlacement()
    {
        if (!puzzleActive)
            return;

        correctObjects++;

        if (correctObjects >= totalObjects)
        {
            CompletePuzzle();
        }
    }

    private void CompletePuzzle()
    {
        puzzleActive = false;

        puzzleContent.SetActive(false);
        puzzleCompletePanel.SetActive(true);

        if (currentPuzzle != null)
        {
            currentPuzzle.CompletePuzzle();
        }

        StartCoroutine(ClosePuzzleAfterDelay());
    }

    private IEnumerator ClosePuzzleAfterDelay()
    {
        yield return new WaitForSeconds(completeDelay);

        puzzleCompletePanel.SetActive(false);
        puzzlePanel.SetActive(false);

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        currentPuzzle = null;
    }
}