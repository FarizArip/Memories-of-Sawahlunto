
using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterEffect : MonoBehaviour
{
    [Header("Typing Settings")]
    [SerializeField, Min(1f)]
    private float charactersPerSecond = 30f;

    private Coroutine typingCoroutine;
    private TMP_Text currentText;

    private AudioManager.SoundType? activeTypingSound;

    public bool IsTyping => typingCoroutine != null;

    // Mulai animasi teks dengan SFX opsional.
    public void Play(
        TMP_Text targetText,
        AudioManager.SoundType? typingSound = null)
    {
        StopAndShowAll();

        if (targetText == null)
        {
            Debug.LogWarning(
                "TypewriterEffect: Target Text belum dihubungkan.",
                this
            );
            return;
        }

        currentText = targetText;

        currentText.maxVisibleCharacters = 0;
        currentText.ForceMeshUpdate();

        int totalCharacters = currentText.textInfo.characterCount;

        if (totalCharacters == 0)
        {
            StopAndShowAll();
            return;
        }

        // Mulai SFX jika jenis suara diberikan.
        if (typingSound.HasValue &&
            AudioManager.Instance != null)
        {
            activeTypingSound = typingSound.Value;
            AudioManager.Instance.PlayLong(
                activeTypingSound.Value, true
            );
        }

        typingCoroutine = StartCoroutine(
            TypeTextRoutine(currentText, totalCharacters)
        );
    }

    private IEnumerator TypeTextRoutine(
        TMP_Text targetText,
        int totalCharacters)
    {
        float delay = 1f / charactersPerSecond;

        for (int visibleCharacters = 1;
            visibleCharacters <= totalCharacters;
            visibleCharacters++)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (targetText == null)
            {
                typingCoroutine = null;
                currentText = null;
                StopTypingSound();
                yield break;
            }

            targetText.maxVisibleCharacters = visibleCharacters;
        }

        targetText.maxVisibleCharacters = totalCharacters;

        typingCoroutine = null;
        currentText = null;

        StopTypingSound();
    }

    public bool Skip()
    {
        if (!IsTyping)
            return false;

        StopAndShowAll();
        return true;
    }

    public void StopAndShowAll()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        if (currentText != null)
        {
            currentText.maxVisibleCharacters = int.MaxValue;
            currentText = null;
        }

        StopTypingSound();
    }

    private void StopTypingSound()
    {
        if (!activeTypingSound.HasValue)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLong(
                activeTypingSound.Value, false
            );
        }

        activeTypingSound = null;
    }

    private void OnDisable()
    {
        StopAndShowAll();
    }
}
