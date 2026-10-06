using System;

[Serializable]
public class StoryCutsceneData
{
    public string cutsceneName;
    public StoryCutsceneLineData[] lines;
}

[Serializable]
public class StoryCutsceneLineData
{
    public string speaker;
    public string background;
    public string text;
}