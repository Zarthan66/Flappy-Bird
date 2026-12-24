using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string mainMenuTarget = "FlappyMainMenu";

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f; // in case we're leaving from a paused game
        SceneManager.LoadScene(sceneName);
    }

    public void RestartGame() => LoadScene(SceneManager.GetActiveScene().name);
    public void BackToMainMenu() => LoadScene(mainMenuTarget);

    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
}