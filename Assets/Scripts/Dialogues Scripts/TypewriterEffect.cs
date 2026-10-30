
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

    public bool IsTyping => typingCoroutine != null;

    // Mulai animasi teks.
    public void Play(TMP_Text targetText)
    {
        // Hentikan animasi sebelumnya jika masih berjalan.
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

        // Sembunyikan karakter sebelum animasi dimulai.
        currentText.maxVisibleCharacters = 0;
        currentText.ForceMeshUpdate();

        int totalCharacters = currentText.textInfo.characterCount;

        // Jika tidak ada teks, langsung selesaikan.
        if (totalCharacters == 0)
        {
            StopAndShowAll();
            return;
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
                yield break;
            }

            targetText.maxVisibleCharacters = visibleCharacters;
        }

        targetText.maxVisibleCharacters = totalCharacters;

        typingCoroutine = null;
        currentText = null;
    }

    // Melewati animasi dan langsung menampilkan seluruh teks.
    public bool Skip()
    {
        if (!IsTyping)
            return false;

        StopAndShowAll();
        return true;
    }

    // Menghentikan animasi dan memastikan teks terlihat sepenuhnya.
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
    }

    private void OnDisable()
    {
        StopAndShowAll();
    }
}
