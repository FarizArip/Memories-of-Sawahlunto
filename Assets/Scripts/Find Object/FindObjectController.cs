using System.Collections;
using UnityEngine;

public class FindObjectController : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private int totalItemsToFind = 5;
    [SerializeField] private GameObject finishPanel;

    [Header("Gameplay UI")]
    [SerializeField] private GameObject searchArea;
    [SerializeField] private GameObject targetListPanel;
    [SerializeField] private GameObject FindObjectPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Quest Integration")]
    [SerializeField] private string objectiveID = "";

    private int foundItems = 0;
    private bool puzzleCompleted = false;
    private Coroutine movementLockRoutine;
    public static bool IsPuzzleOpen { get; private set; }

    private void OnDisable()
    {
        if (movementLockRoutine != null)
        {
            StopCoroutine(movementLockRoutine);
            movementLockRoutine = null;
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetHiddenObjectActive(false);
        }

        IsPuzzleOpen = false;
    }

    public void RegisterFoundItem()
    {
        if (puzzleCompleted)
            return;

        foundItems++;

        Debug.Log("Hidden Object ditemukan: " +
                  foundItems + "/" + totalItemsToFind);

        // Memeriksa apakah seluruh benda sudah ditemukan
        if (foundItems >= totalItemsToFind)
        {
            puzzleCompleted = true;

            // Memainkan SFX ketika Hidden Object Puzzle selesai
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play(
                    AudioManager.SoundType.GameplaySuccess
                );
            }

            // Menyelesaikan Objective Hidden Object
            if (QuestManager.Instance != null)
            {
                bool objectiveCompleted =
                    QuestManager.Instance.CompleteObjective(objectiveID);

                if (objectiveCompleted)
                {
                    Debug.Log("Objective berhasil diselesaikan: " + objectiveID);
                }
                else
                {
                    Debug.LogWarning(
                        "Objective gagal diselesaikan: " + objectiveID
                    );
                }
            }
            else
            {
                Debug.LogWarning("QuestManager belum tersedia!");
            }

            // Menyembunyikan UI pencarian
            // if (searchArea != null)
            //     searchArea.SetActive(false);

            // if (targetListPanel != null)
            //     targetListPanel.SetActive(false);

            // if (FindObjectPanel != null)
            //     FindObjectPanel.SetActive(false);

            // Menampilkan Finish Panel
            if (finishPanel != null)
                finishPanel.SetActive(true);

            Debug.Log("Hidden Object Puzzle Selesai!");

            StartCoroutine(ClosePuzzleAfterDelay());
        }
    }

    private IEnumerator ClosePuzzleAfterDelay()
    {
        Debug.Log("Finish Panel aktif selama 3 detik.");

        yield return new WaitForSecondsRealtime(3f);

        Debug.Log("Menutup Hidden Object Puzzle.");

        if (FindObjectPanel != null)
        {
            FindObjectPanel.SetActive(false);
        }

        IsPuzzleOpen = false;

        if (finishPanel != null)
        {
            finishPanel.SetActive(false);
        }

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetHiddenObjectActive(false);
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }
    }
    
    private IEnumerator DisableMovementAfterOneFrame()
    {
        // Menunggu satu frame agar inisialisasi Player selesai
        yield return null;

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }
        else
        {
            Debug.LogWarning("PlayerMovement belum terhubung!");
        }

        movementLockRoutine = null;
    }

    public void OpenPuzzle()
    {
        if (FindObjectPanel == null)
        {
            Debug.LogWarning(
                "Find Object Panel belum dihubungkan!",
                this
            );
            return;
        }

        IsPuzzleOpen = true;

        // Membuka panel pencarian.
        FindObjectPanel.SetActive(true);

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetHiddenObjectActive(true);
        }

        // Mengunci movement Player.
        if (movementLockRoutine != null)
        {
            StopCoroutine(movementLockRoutine);
        }

        movementLockRoutine = StartCoroutine(
            DisableMovementAfterOneFrame()
        );
    }
    public void ClosePuzzle()
    {
        // Menutup seluruh Hidden Object Canvas
        gameObject.SetActive(false);
    }
}
