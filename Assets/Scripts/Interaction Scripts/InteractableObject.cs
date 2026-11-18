using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactionIndicator;

    private NPCDialogue npcDialogue;
    private PuzzleInteractable puzzleInteractable;
    private HazardSequenceTrigger hazardSequenceTrigger;
    private PlatformingSequenceTrigger platformingSequenceTrigger;
    private StoryCutsceneTrigger storyCutsceneTrigger;
    private MuseumEntrance museumEntrance;
    private FindObjectTrigger findObjectTrigger;
    private PhotoGalleryInteractable photoGalleryInteractable;
    private PhotoZoneUnlockTrigger photoZoneUnlockTrigger;
    private bool photoZoneAlreadyInteracted = false;
    

    private void Awake()
    {
        npcDialogue = GetComponent<NPCDialogue>();
        puzzleInteractable = GetComponent<PuzzleInteractable>();
        hazardSequenceTrigger = GetComponent<HazardSequenceTrigger>();
        platformingSequenceTrigger = GetComponent<PlatformingSequenceTrigger>();
        storyCutsceneTrigger = GetComponent<StoryCutsceneTrigger>();
        museumEntrance = GetComponent<MuseumEntrance>();
        findObjectTrigger = GetComponent<FindObjectTrigger>();
        photoGalleryInteractable = GetComponent<PhotoGalleryInteractable>();
        photoZoneUnlockTrigger = GetComponent<PhotoZoneUnlockTrigger>();
    }

    private void Start()
    {
        HideInteractionIndicator();
    }

    public void Interact()
    {
        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }

        if (IsCompletedQuestNPC())
        {
            HideInteractionIndicator();
            return;
        }

        // Photo Spot hanya dapat diinteraksi satu kali.
        if (photoZoneUnlockTrigger != null && photoZoneAlreadyInteracted)
        {
            HideInteractionIndicator();
            return;
        }

        // Jika objek ini adalah galeri foto,
        // buka UI galeri dan hentikan proses interaksi lainnya.
        if (photoGalleryInteractable != null)
        {
            HideInteractionIndicator();
            photoGalleryInteractable.Interact();
            return;
        }

        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(true);
        }

        // Jika NPC memiliki StoryCutsceneTrigger,
        // langsung jalankan cutscene.
        if (storyCutsceneTrigger != null)
        {
            storyCutsceneTrigger.PlayCutscene();
            return;
        }

        if (npcDialogue != null)
        {
            if (hazardSequenceTrigger != null)
            {
                hazardSequenceTrigger.PrepareHazardSequence();
            }

            if (museumEntrance != null)
            {
                museumEntrance.PrepareMuseumEntrance();
            }

            if (findObjectTrigger != null)
            {
                findObjectTrigger.PrepareHiddenObject();
            }
            
           if (photoZoneUnlockTrigger != null)
            {
                Debug.Log("Memanggil PreparePhotoZoneUnlock!");

                photoZoneUnlockTrigger.PreparePhotoZoneUnlock();
            }

            if (photoZoneUnlockTrigger != null)
            {
                photoZoneAlreadyInteracted = true;
                HideInteractionIndicator();
            }

            if (platformingSequenceTrigger != null)
            {
                platformingSequenceTrigger.PreparePlatformingSequence();
            }

            npcDialogue.StartNPCDialogue();
            return;
        }

        if (puzzleInteractable != null)
        {
            puzzleInteractable.StartPuzzle();
            return;
        }
        
    }

    public void ShowInteractionIndicator()
    {
        if (IsCompletedQuestNPC())
            return;

        if (photoZoneUnlockTrigger != null && photoZoneAlreadyInteracted)
            return;

        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(true);
        }
    }

    public void HideInteractionIndicator()
    {
        if (interactionIndicator != null)
        {
            interactionIndicator.SetActive(false);
        }
    }

    public void HideCompletedHazardNPC()
    {
        // Sembunyikan indikator interaksi
        HideInteractionIndicator();

        // Sembunyikan sprite NPC dan seluruh child-nya
        SpriteRenderer[] sprites =
            GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer sprite in sprites)
        {
            if (sprite != null)
            {
                sprite.enabled = false;
            }
        }

        // Nonaktifkan collider agar NPC tidak bisa diinteraksikan
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>(true);

        foreach (Collider2D col in colliders)
        {
            if (col != null)
            {
                col.enabled = false;
            }
        }
    }

    private bool IsCompletedQuestNPC()
    {
        return npcDialogue != null &&
            hazardSequenceTrigger == null &&
            storyCutsceneTrigger == null &&
            npcDialogue.IsQuestInteractionCompleted;
    }
}