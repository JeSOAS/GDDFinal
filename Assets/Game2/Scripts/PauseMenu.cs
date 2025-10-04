using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI root for pause menu (Canvas or Panel)")]
    [SerializeField] private GameObject pauseUI;

    [Header("Title scene name (for Back to Title)")]
    [SerializeField] private string titleSceneName = "Title";

    [Header("Key to toggle pause")]
    [SerializeField] private KeyCode toggleKey = KeyCode.Escape;

    private bool isPaused;

    private void Awake()
    {
        if (pauseUI != null) pauseUI.SetActive(false);
        // Just in case a previous scene left timescale altered
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (pauseUI != null) pauseUI.SetActive(true);

        // Free the cursor for menu navigation (optional for mouse/keyboard games)
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (pauseUI != null) pauseUI.SetActive(false);
    }

    public void RestartLevel()
    {
        // Make sure time scale is restored before reload
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void BackToTitle()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(titleSceneName);
    }

    private void OnDestroy()
    {
        // Safety: never leave the game slowed if this object is destroyed
        if (isPaused)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}
