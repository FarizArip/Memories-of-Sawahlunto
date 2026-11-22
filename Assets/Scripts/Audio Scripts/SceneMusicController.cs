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

        AudioManager.Instance.ChangeMusic(sceneMusic);
    }
}