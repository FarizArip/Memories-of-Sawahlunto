using UnityEngine;

public class SceneMusicController : MonoBehaviour
{
    [Header("Scene Music")]
    [SerializeField] private AudioManager.SoundType sceneMusic;

    
    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogWarning(
                "[SceneMusicController] AudioManager belum tersedia!",
                this
            );
            return;
        }

        // Periksa apakah BGM ini milik Prologue.
        if (sceneMusic == AudioManager.SoundType.PrologueMusic)
        {
            if (SaveManager.Instance != null &&
                SaveManager.Instance.CurrentData != null &&
                SaveManager.Instance.CurrentData.hasCompletedPrologue)
            {
                // Prologue sudah selesai, jangan putar BGM.
                return;
            }
        }

        AudioManager.Instance.ChangeMusic(sceneMusic);
    }

}