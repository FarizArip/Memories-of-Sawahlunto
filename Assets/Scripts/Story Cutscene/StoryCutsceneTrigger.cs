using UnityEngine;

public class StoryCutsceneTrigger : MonoBehaviour
{
    [SerializeField] private string cutsceneID;

    public void PlayCutscene()
    {
        if (StoryCutsceneManager.Instance == null)
        {
            Debug.LogWarning(
                "StoryCutsceneTrigger: StoryCutsceneManager tidak ditemukan."
            );

            return;
        }

        StoryCutsceneManager.Instance.StartCutscene(
            cutsceneID
        );
    }
}