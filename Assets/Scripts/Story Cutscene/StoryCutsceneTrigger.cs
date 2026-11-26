
using UnityEngine;

public class StoryCutsceneTrigger : MonoBehaviour
{
    [SerializeField] private string cutsceneID;

    public void PlayCutscene()
    {
        if (string.IsNullOrWhiteSpace(cutsceneID))
        {
            Debug.LogWarning(
                "StoryCutsceneTrigger: Cutscene ID belum diisi.",
                this
            );

            return;
        }

        if (StoryCutsceneManager.Instance == null)
        {
            Debug.LogWarning(
                "StoryCutsceneTrigger: StoryCutsceneManager tidak ditemukan."
            );

            return;
        }

        StoryCutsceneManager.Instance.StartCutscene(cutsceneID);
    }
}
