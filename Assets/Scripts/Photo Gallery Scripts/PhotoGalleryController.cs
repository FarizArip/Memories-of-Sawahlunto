
using UnityEngine;

public class PhotoGalleryController : MonoBehaviour
{
    [Header("Gallery UI")]
    [SerializeField] private GameObject galleryPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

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
}
