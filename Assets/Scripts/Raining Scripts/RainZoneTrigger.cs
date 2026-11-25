
using UnityEngine;

public class RainZoneTrigger : MonoBehaviour
{
    [Header("Rain Controller")]
    [SerializeField] private RainAmbienceController rainController;

    [Header("Trigger Settings")]
    [SerializeField] private bool startRainOnEnter = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Pastikan yang memasuki trigger adalah player.
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (rainController == null)
        {
            Debug.LogWarning(
                "[RainZoneTrigger] Rain Controller belum dihubungkan!",
                this
            );
            return;
        }

        if (startRainOnEnter)
        {
            rainController.StartRain();
        }
        else
        {
            rainController.StopRain();
        }
    }
}
