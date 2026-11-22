
using UnityEngine;

public class MainMenuAudioController : MonoBehaviour
{
    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ChangeMusic(
                AudioManager.SoundType.MainMenuMusic
            );
        }
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
        }
    }
}
