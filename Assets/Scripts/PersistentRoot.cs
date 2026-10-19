using UnityEngine;
using UnityEngine.SceneManagement;



public class PersistentRoot : MonoBehaviour
{
    private static PersistentRoot instance;
    [SerializeField] private string initialSceneName = "MainMenu";

    private void Awake()
    {
        // Cegah PersistentRoot dibuat lebih dari satu kali.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Pertahankan objek beserta seluruh child-nya
        // ketika berpindah Scene.
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (!string.IsNullOrWhiteSpace(initialSceneName))
        {
            SceneManager.LoadScene(initialSceneName);
        }
    }
}