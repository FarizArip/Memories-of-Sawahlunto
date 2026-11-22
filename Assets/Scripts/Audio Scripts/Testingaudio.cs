
using UnityEngine;
using UnityEngine.InputSystem;

public class AudioTest : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            AudioManager.Instance.Play(AudioManager.SoundType.Jump);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            AudioManager.Instance.Play(AudioManager.SoundType.Hurt);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            AudioManager.Instance.Play(AudioManager.SoundType.GameplaySuccess);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            AudioManager.Instance.Play(AudioManager.SoundType.ButtonClick);
        
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
            AudioManager.Instance.PlayLong(AudioManager.SoundType.Jump, true);

        if (Keyboard.current.digit6Key.wasPressedThisFrame)
            AudioManager.Instance.PlayLong(AudioManager.SoundType.Jump, false);

        if (Keyboard.current.digit7Key.wasPressedThisFrame)
        {
            AudioManager.Instance.ChangeMusic(
                AudioManager.SoundType.MainMenuMusic
            );
        }

        if (Keyboard.current.digit8Key.wasPressedThisFrame)
        {
            AudioManager.Instance.StopMusic();
        }
    }
}
