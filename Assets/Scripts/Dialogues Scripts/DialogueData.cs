
using UnityEngine;

public enum MiniCutsceneDisplayMode
{
    DuringDialogue,
    AfterDialogue
}

[System.Serializable]
public class DialogueLine
{
    [TextArea(2, 5)]
    public string dialogueText;

    public string speakerName;
    public Sprite portrait;
}

[System.Serializable]
public class MiniCutsceneData
{
    [Header("Mini Cutscene Image")]
    public Sprite image;

    [Header("Display Settings")]
    public MiniCutsceneDisplayMode displayMode;

    [Header("Dialogue Range")]
    [Min(0)]
    public int startLineIndex;

    [Min(0)]
    public int endLineIndex;
}

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    [Header("Default Speaker")]
    public string defaultSpeakerName;
    public Sprite defaultPortrait;

    [Header("Dialogue Lines")]
    public DialogueLine[] dialogueLines;

    [Header("Mini Cutscenes")]
    public MiniCutsceneData[] miniCutscenes;
}
