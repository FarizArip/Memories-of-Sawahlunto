
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public enum SoundType
    {
        Jump,
        Hurt,
        GameplaySuccess,
        ButtonClick,
        MainMenuMusic,
        CameraOpen,
        PhotoCapture,
        FootstepOutdoor,
        FootstepIndoor,
        ObjectFound,
        HubMusic,
        Map1Music,
        Map2Music,
        Map3Music,
        Map4Music,
        PrologueMusic,
        EpilogueMusic,
        JournalWriting,
        WaterSplash,
        RainAmbience,
        DialogueTyping
    }

    [System.Serializable]
    public class Sound
    {
        public SoundType Type;
        public AudioClip Clip;

        [Range(0f, 1f)]
        public float Volume = 1f;
    }

    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Sound Library")]
    [SerializeField] private Sound[] allSounds;

    private Dictionary<SoundType, Sound> soundDictionary =
        new Dictionary<SoundType, Sound>();

    private Dictionary<SoundType, AudioSource> activeLongSounds =
        new Dictionary<SoundType, AudioSource>();

    private SoundType? currentMusicType;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        InitializeSounds();
    }

    private void InitializeSounds()
    {
        soundDictionary.Clear();

        foreach (Sound sound in allSounds)
        {
            if (sound.Clip == null)
            {
                Debug.LogWarning(
                    $"Audio clip for {sound.Type} is missing!"
                );
                continue;
            }

            soundDictionary[sound.Type] = sound;
        }
    }

    public void Play(SoundType type)
    {
        if (!soundDictionary.TryGetValue(type, out Sound sound))
        {
            Debug.LogWarning($"Sound type {type} not found!");
            return;
        }

        if (sound.Clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(sound.Clip, sound.Volume);
    }


    public void PlayLong(SoundType type, bool action)
    {
        if (action)
        {
            if (activeLongSounds.ContainsKey(type))
                return;

            if (!soundDictionary.TryGetValue(type, out Sound sound))
            {
                Debug.LogWarning($"Sound type {type} not found!");
                return;
            }

            if (sound.Clip == null)
            {
                Debug.LogWarning($"Audio clip for {type} is missing!");
                return;
            }

            GameObject loopObject = new GameObject("LoopingSFX");
            loopObject.transform.SetParent(transform);

            AudioSource source = loopObject.AddComponent<AudioSource>();

            source.clip = sound.Clip;
            source.volume = sound.Volume;
            source.loop = true;
            source.playOnAwake = false;

            source.Play();

            activeLongSounds.Add(type, source);
        }
        else
        {
            if (activeLongSounds.TryGetValue(type, out AudioSource source))
            {
                source.Stop();

                activeLongSounds.Remove(type);

                Destroy(source.gameObject);
            }
        }
    }

    public void ChangeMusic(SoundType type)
    {
        if (!soundDictionary.TryGetValue(type, out Sound track))
        {
            Debug.LogWarning($"Music track {type} not found!");
            return;
        }

        if (track.Clip == null || musicSource == null)
        {
            Debug.LogWarning($"Music source or clip is missing!");
            return;
        }

        // Jangan mulai ulang musik yang sama
        if (currentMusicType == type && musicSource.isPlaying)
            return;

        musicSource.clip = track.Clip;
        musicSource.volume = track.Volume;
        musicSource.loop = true;

        musicSource.Play();

        currentMusicType = type;
    }

    public void StopMusic()
    {
        if (musicSource == null)
            return;

        musicSource.Stop();
        musicSource.clip = null;

        currentMusicType = null;
    }


}
