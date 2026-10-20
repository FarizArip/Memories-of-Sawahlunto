using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    [TextArea(2, 5)]
    public string dialogueText;

    public string speakerName;
    public Sprite portrait;
}

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public string defaultSpeakerName;
    public Sprite defaultPortrait;

    public DialogueLine[] dialogueLines;
}