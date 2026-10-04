using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHazardCollision : MonoBehaviour
{
    private bool isRestarting = false;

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

        RestartLevel();
    }

    private void RestartLevel()
    {
        if (isRestarting)
            return;

        isRestarting = true;

        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.buildIndex);
    }
}