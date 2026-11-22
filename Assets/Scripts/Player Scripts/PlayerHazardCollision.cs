using UnityEngine;

public class PlayerHazardCollision : MonoBehaviour
{
    private HazardSequenceController hazardController;

    private void Awake()
    {
        hazardController = FindFirstObjectByType<HazardSequenceController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckHazard(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckHazard(collision.collider);
    }

    private void CheckHazard(Collider2D other)
    {
        Hazard hazard = other.GetComponentInParent<Hazard>();

        if (hazard == null)
            return;

        if (hazardController == null)
            return;

        if (!hazardController.IsHazardActive)
        return;

        // Putar suara ketika Rian terkena hazard
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(
                AudioManager.SoundType.Hurt
            );
        }

        hazardController.RespawnPlayer();
    }
}