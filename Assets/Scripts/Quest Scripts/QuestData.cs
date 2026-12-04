
using System;
using UnityEngine;

// Jenis objektif yang bisa diselesaikan oleh Player.
public enum QuestObjectiveType
{
    NPCInteraction,
    HazardComplete,
    PhotoTaken,
    PuzzleComplete
}

// Data untuk satu objektif di dalam sebuah quest.
[Serializable]
public class QuestObjectiveData
{
    [Header("Objective Info")]

    [SerializeField]
    private string objectiveID;

    [SerializeField]
    private QuestObjectiveType objectiveType;

    [SerializeField]
    private string targetID;

    public string ObjectiveID => objectiveID;
    public QuestObjectiveType ObjectiveType => objectiveType;
    public string TargetID => targetID;
}

// Template data untuk satu quest.
[CreateAssetMenu(
    fileName = "NewQuestData",
    menuName = "Game/Quests/Quest Data"
)]
public class QuestData : ScriptableObject
{
    [Header("Quest Info")]

    [SerializeField]
    private string questID;

    [SerializeField]
    private string questTitle;

    [Header("Quest Objectives")]

    [SerializeField]
    private QuestObjectiveData[] objectives;

    public string QuestID => questID;
    public string QuestTitle => questTitle;
    public QuestObjectiveData[] Objectives => objectives;
}
