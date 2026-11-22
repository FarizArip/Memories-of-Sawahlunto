using UnityEngine;

public class PuzzleInteractable : MonoBehaviour
{
    private InteractableObject interactableObject;
    private bool puzzleCompleted = false;

    private PuzzleManager puzzleManager;

    private void Awake()
    {
        puzzleManager = FindFirstObjectByType<PuzzleManager>();
    }

    public void StartPuzzle()
    {
        // Debug.Log("START PUZZLE TERPANGGIL");

        if (puzzleCompleted)
            return;

        if (puzzleManager == null)
        {
            Debug.Log("PUZZLE MANAGER = NULL");
            return;
        }

        // Debug.Log("PUZZLE MANAGER DITEMUKAN");

        puzzleManager.StartPuzzle(this);
    }

    public void CompletePuzzle()
    {
        puzzleCompleted = true;
    }

}