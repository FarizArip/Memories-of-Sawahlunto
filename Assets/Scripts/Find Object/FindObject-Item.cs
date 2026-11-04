using UnityEngine;

public class FindObjectItem : MonoBehaviour
{
    [SerializeField] private GameObject strikeThrough;
    [SerializeField] private FindObjectController puzzleController;

    private bool isFound = false;

    
    public void MarkAsFound()
    {
        if (isFound)
            return;

        isFound = true;

        // Mengaktifkan garis pada Target List
        if (strikeThrough != null)
        {
            strikeThrough.SetActive(true);
        }

        // Memberitahu Controller bahwa benda ditemukan
        if (puzzleController != null)
        {
            puzzleController.RegisterFoundItem();
        }

        // Menghilangkan benda dari area pencarian
        gameObject.SetActive(false);
    }
}
