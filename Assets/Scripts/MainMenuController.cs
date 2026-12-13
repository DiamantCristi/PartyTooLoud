using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private int gameSceneBuildIndex = 1;

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(gameSceneBuildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}