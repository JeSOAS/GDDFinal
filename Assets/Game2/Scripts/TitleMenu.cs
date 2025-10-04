using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleMenu : MonoBehaviour
{
    [Header("Scene names (match your Build Settings)")]
    [SerializeField] private string game1Scene = "Game1";
    [SerializeField] private string game2Scene = "Game2";
    [SerializeField] private string game3Scene = "Game3";

    public void LoadGame1() => LoadScene(game1Scene);
    public void LoadGame2() => LoadScene(game2Scene);
    public void LoadGame3() => LoadScene(game3Scene);

    public void ExitGame()
    {
        // Make sure time is normal if quitting from a paused state
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f; // normalize timescale in case we came from a paused scene
        SceneManager.LoadScene(sceneName);
    }
}
