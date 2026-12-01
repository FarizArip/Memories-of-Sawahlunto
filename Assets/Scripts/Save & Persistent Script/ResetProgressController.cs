
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetProgressController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string persistentSceneName = "PersistentScene";

    public void ConfirmReset()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager tidak ditemukan.");
            return;
        }

        // Hapus file progress.
        try
        {
            SaveManager.Instance.DeleteProgress();
        }
        catch
        {
            return;
        }

        // Hancurkan PersistentRoot lama.
        PersistentRoot root =
            FindFirstObjectByType<PersistentRoot>();

        if (root != null)
        {
            Destroy(root.gameObject);
        }

        // Muat ulang PersistentScene.
        SceneManager.LoadScene(persistentSceneName);
    }
}
