
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Journal Entry",
    menuName = "Game/Journal Entry"
)]
public class JournalData : ScriptableObject
{
    [Header("Journal Content")]

    [SerializeField] private string journalTitle;

    [TextArea(5, 15)]
    [SerializeField] private string journalContent;

    public string JournalTitle => journalTitle;
    public string JournalContent => journalContent;
}
