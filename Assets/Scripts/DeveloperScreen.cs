using UnityEngine;
using UnityEngine.SceneManagement;

public class DeveloperScreen : MonoBehaviour
{
    private void Start()
    {
        Invoke(nameof(LoadMainMenu), 12f);
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}