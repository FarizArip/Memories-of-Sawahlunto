
using UnityEngine;

public class FootstepAudioController : MonoBehaviour
{
    public enum FootstepSurface
    {
        Outdoor,
        Indoor
    }

    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Footstep Settings")]
    [SerializeField] private FootstepSurface currentSurface =
        FootstepSurface.Outdoor;

    [SerializeField] private string walkStateName = "rian-walk";

    private AudioManager.SoundType? activeFootstepType;

    private void Update()
    {
        if (animator == null || AudioManager.Instance == null)
            return;

        bool isWalking = false;

        if (animator.IsInTransition(0))
        {
            isWalking = animator
                .GetNextAnimatorStateInfo(0)
                .IsName(walkStateName);
        }
        else
        {
            isWalking = animator
                .GetCurrentAnimatorStateInfo(0)
                .IsName(walkStateName);
        }

        if (!isWalking)
        {
            StopFootstep();
            return;
        }

        AudioManager.SoundType targetType =
            currentSurface == FootstepSurface.Outdoor
            ? AudioManager.SoundType.FootstepOutdoor
            : AudioManager.SoundType.FootstepIndoor;

        if (activeFootstepType == targetType)
            return;

        StopFootstep();

        AudioManager.Instance.PlayLong(targetType, true);
        activeFootstepType = targetType;
    }

    public void SetSurface(FootstepSurface newSurface)
    {
        currentSurface = newSurface;
    }

    private void StopFootstep()
    {
        if (!activeFootstepType.HasValue)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLong(
                activeFootstepType.Value, false
            );
        }

        activeFootstepType = null;
    }

    private void OnDisable()
    {
        StopFootstep();
    }
}
