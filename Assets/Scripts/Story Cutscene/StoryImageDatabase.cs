using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "StoryImageDatabase",
    menuName = "Game/Story Image Database"
)]
public class StoryImageDatabase : ScriptableObject
{
    [System.Serializable]
    public class StoryImageEntry
    {
        public string id;
        public Sprite sprite;
    }

    [SerializeField] private List<StoryImageEntry> images =
        new List<StoryImageEntry>();

    private Dictionary<string, Sprite> imageDictionary;

    public void Initialize()
    {
        imageDictionary = new Dictionary<string, Sprite>();

        foreach (StoryImageEntry entry in images)
        {
            if (entry == null)
                continue;

            if (string.IsNullOrWhiteSpace(entry.id))
                continue;

            if (entry.sprite == null)
                continue;

            if (!imageDictionary.ContainsKey(entry.id))
            {
                imageDictionary.Add(entry.id, entry.sprite);
            }
            else
            {
                Debug.LogWarning(
                    $"StoryImageDatabase: ID gambar '{entry.id}' duplikat."
                );
            }
        }
    }

    public Sprite GetSprite(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        if (imageDictionary == null)
        {
            Initialize();
        }

        if (imageDictionary.TryGetValue(id, out Sprite sprite))
        {
            return sprite;
        }

        Debug.LogWarning(
            $"StoryImageDatabase: Tidak menemukan image ID '{id}'."
        );

        return null;
    }
}