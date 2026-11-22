using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PuzzleDropTarget : MonoBehaviour, IDropHandler
{
    [SerializeField] private int targetID;

    private RectTransform rectTransform;
    private Image targetImage;

    private bool solved = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetImage = GetComponent<Image>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (solved)
            return;

        if (eventData.pointerDrag == null)
            return;

        PuzzleDragItem item =
            eventData.pointerDrag.GetComponent<PuzzleDragItem>();

        if (item == null)
            return;

        if (item.ObjectID == targetID)
        {
            solved = true;

            // Pindahkan object ke posisi target
            item.PlaceCorrectly(rectTransform);

            // Hilangkan siluet
            if (targetImage != null)
            {
                targetImage.enabled = false;
                targetImage.raycastTarget = false;
            }
        }
    }
}