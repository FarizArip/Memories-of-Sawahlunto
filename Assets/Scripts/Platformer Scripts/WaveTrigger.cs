
using UnityEngine;

public class WaveAttackTrigger : MonoBehaviour
{
    [Header("Wave Reference")]
    [SerializeField] private WaveObstacleController wave;

    [Header("Wave Points")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform endPoint;

    [Header("Trigger Settings")]
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered;
    private void OnEnable()
    {
        hasTriggered = false;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check whether the object is the Player
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (triggerOnce && hasTriggered)
            return;

        if (wave == null || spawnPoint == null || endPoint == null)
        {
            Debug.LogWarning("WaveAttackTrigger references are missing!");
            return;
        }

        hasTriggered = true;

        // Launch wave
        wave.Launch(spawnPoint, endPoint);
    }
}
