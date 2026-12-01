using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private GameObject interactionIndicator;

    private NPCDialogue npcDialogue;
    private PuzzleInteractable puzzleInteractable;
    private HazardSequenceTrigger hazardSequenceTrigger;
    private FindObjectTrigger findObjectTrigger;
    private PlatformingSequenceTrigger platformingSequenceTrigger;
    private StealthSequenceTrigger stealthSequenceTrigger;
    private StoryCutsceneTrigger storyCutsceneTrigger;
    private MuseumEntrance museumEntrance;
    private PhotoGalleryInteractable photoGalleryInteractable;
    private PhotoZoneUnlockTrigger photoZoneUnlockTrigger;
    private bool photoZoneAlreadyInteracted = false;
    

    private void Awake()
    {
        npcDialogue = GetComponent<NPCDialogue>();
        puzzleInteractable = GetComponent<PuzzleInteractable>();
        hazardSequenceTrigger = GetComponent<HazardSequenceTrigger>();
        platformingSequenceTrigger = GetComponent<PlatformingSequenceTrigger>();
        stealthSequenceTrigger = GetComponent<StealthSequenceTrigger>();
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

    private void PlayInteractionSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.ButtonClick
            );
        }
    }

    public void Interact()
    {
        // Kunci interaksi selama Find Hidden Object terbuka.
        if (FindObjectController.IsPuzzleOpen)
        {
            return;
        }
        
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
            PlayInteractionSound();
            photoGalleryInteractable.Interact();
            return;
        }

        if (puzzleInteractable != null)
        {
            PlayInteractionSound();
            puzzleInteractable.StartPuzzle();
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
            HideInteractionIndicator();
            PlayInteractionSound();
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

            if (stealthSequenceTrigger != null)
            {
                stealthSequenceTrigger.PrepareStealthSequence();
            }

            
            PlayInteractionSound();
            npcDialogue.StartNPCDialogue();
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