
using System;
using System.Collections.Generic;

[Serializable]
public class QuestSaveData
{
    // ID quest yang sedang dikerjakan.
    // Kosong jika tidak ada quest aktif.
    public string activeQuestID = "";

    // Daftar ID quest yang sudah selesai.
    public List<string> completedQuestIDs = new List<string>();

    // Daftar ID objektif yang sudah selesai.
    // Termasuk interaksi NPC dan hazard yang sudah dilewati.
    public List<string> completedObjectiveIDs = new List<string>();

    // Status apakah Story Cutscene Prolog sudah selesai.
    public bool hasCompletedPrologue = false;

    // Status apakah Story Cutscene Epilog sudah selesai.
    public bool hasCompletedEpilogue = false;

    // Status apa sudah pernah masuk Museum
    public bool hasEnteredMuseum = false;
}
