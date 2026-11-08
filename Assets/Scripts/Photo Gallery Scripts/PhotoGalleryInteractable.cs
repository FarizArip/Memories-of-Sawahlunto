
using UnityEngine;

public class PhotoGalleryInteractable : MonoBehaviour
{
    [Header("Photo Gallery")]
    [SerializeField] private PhotoGalleryController photoGalleryController;

    private InteractableObject interactableObject;

    private void Awake()
    {
        interactableObject = GetComponent<InteractableObject>();
    }

    public void Interact()
    {
        if (photoGalleryController == null)
        {
            Debug.LogWarning(
                "PhotoGalleryController belum dihubungkan!",
                this
            );
            return;
        }

        if (photoGalleryController.IsOpen)
            return;

        // Sembunyikan indikator interaksi.
        if (interactableObject != null)
        {
            interactableObject.HideInteractionIndicator();
        }

        // Buka Photo Gallery.
        photoGalleryController.OpenGallery();
    }
}
