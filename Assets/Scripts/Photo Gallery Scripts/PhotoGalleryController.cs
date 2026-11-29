using TMPro;
using UnityEngine;

public class PhotoGalleryController : MonoBehaviour
{
    [Header("Gallery UI")]
    [SerializeField] private GameObject galleryPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Photo Counter")]
    [SerializeField] private TMP_Text photoCountText;
    [SerializeField] private PhotoGallerySlot[] photoSlots;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (galleryPanel != null)
        {
            galleryPanel.SetActive(false);
        }

        IsOpen = false;
    }

    public void OpenGallery()
    {
        if (galleryPanel == null)
        {
            Debug.LogWarning("GalleryPanel belum diatur.", this);
            return;
        }

        galleryPanel.SetActive(true);
        RefreshPhotoCount();
        IsOpen = true;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetPhotoGalleryOpen(true);
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }
    }

    public void CloseGallery()
    {
        if (galleryPanel == null)
            return;

        galleryPanel.SetActive(false);
        IsOpen = false;

        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.SetPhotoGalleryOpen(false);
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }
    }

    private void RefreshPhotoCount()
    {
        int unlockedCount = 0;
        int totalCount = 0;

        if (photoSlots != null)
        {
            foreach (PhotoGallerySlot slot in photoSlots)
            {
                if (slot == null)
                    continue;

                totalCount++;

                slot.RefreshSlot();

                if (slot.IsUnlocked)
                    unlockedCount++;
            }
        }

        if (photoCountText != null)
        {
            photoCountText.text = $"Koleksi Foto {unlockedCount}/{totalCount}";
        }
    }

    private void OnEnable()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnObjectiveCompleted += HandleObjectiveCompleted;
        }

        RefreshPhotoCount();
    }

    private void OnDisable()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnObjectiveCompleted -= HandleObjectiveCompleted;
        }
    }

    private void HandleObjectiveCompleted(string completedObjectiveID)
    {
        RefreshPhotoCount();
    }
}
