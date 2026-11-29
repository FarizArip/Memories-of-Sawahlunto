
using UnityEngine;
using UnityEngine.UI;

public class PhotoGallerySlot : MonoBehaviour
{
    [Header("Photo Settings")]
    [SerializeField] private Image photoImage;
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite unlockedSprite;

    [Header("Quest Settings")]
    [SerializeField] private string objectiveID = "MARKET_PHOTO_TAKEN";

    private void OnEnable()
    {
        RefreshSlot();
    }

    public bool IsUnlocked
    {
        get
        {
            return QuestManager.Instance != null &&
                !string.IsNullOrEmpty(objectiveID) &&
                QuestManager.Instance.HasCompletedObjective(objectiveID);
        }
    }

    public void RefreshSlot()
    {
        SetUnlocked(IsUnlocked);
    }
    
    public void SetUnlocked(bool isUnlocked)
    {
        if (photoImage == null)
        {
            Debug.LogWarning(
                "PhotoGallerySlot: Photo Image belum diisi.",
                this
            );
            return;
        }

        photoImage.sprite = isUnlocked
            ? unlockedSprite
            : lockedSprite;

        photoImage.enabled = true;
    }
}
