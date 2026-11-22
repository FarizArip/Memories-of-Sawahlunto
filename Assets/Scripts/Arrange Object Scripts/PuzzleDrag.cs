using UnityEngine;
using UnityEngine.EventSystems;

public class PuzzleDragItem : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Puzzle")]
    [SerializeField] private int objectID;

    public int ObjectID => objectID;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private PuzzleManager puzzleManager;

    private Vector2 startPosition;
    private Transform startParent;

    private bool placedCorrectly;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        puzzleManager = FindFirstObjectByType<PuzzleManager>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (placedCorrectly)
            return;

        startPosition = rectTransform.anchoredPosition;
        startParent = transform.parent;

        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (placedCorrectly)
            return;

        RectTransform parentRect =
            transform.parent as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPosition))
        {
            rectTransform.anchoredPosition = localPosition;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (placedCorrectly)
            return;

        canvasGroup.blocksRaycasts = true;

        ReturnToStart();
    }

    public void PlaceCorrectly(RectTransform target)
    {
        placedCorrectly = true;

        // Memainkan SFX ketika objek berhasil ditempatkan
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.ObjectFound
            );
        }

        canvasGroup.blocksRaycasts = false;

        transform.SetParent(target.parent);

        rectTransform.anchoredPosition =
            target.anchoredPosition;

        if (puzzleManager != null)
        {
            puzzleManager.RegisterCorrectPlacement();
        }
    }

    public void ReturnToStart()
    {
        transform.SetParent(startParent);
        rectTransform.anchoredPosition = startPosition;
    }
}