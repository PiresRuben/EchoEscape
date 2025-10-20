using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenuManager : MonoBehaviour
{
    [Header("UI Roots")]
    public GameObject rootCanvas;     // PauseMenuCanvas
    public GameObject pausePanel;     // PauseManager
    public GameObject settingsPanel;  // SettingsMenu

    public GameObject pauseMenuUI;
    public GameObject settingsMenuUI;

    [Header("Buttons (on Pause Panel)")]
    public Button resumeButton;
    public Button settingsButton;
    public Button saveButton;
    public Button exitButton;

    bool isPaused;

    void Start()
    {
        // start hidden
        rootCanvas.SetActive(false);
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);

        resumeButton.onClick.AddListener(Resume);
        settingsButton.onClick.AddListener(OpenSettings);
        saveButton.onClick.AddListener(SaveGame);
        exitButton.onClick.AddListener(ExitGame);
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;

        rootCanvas.SetActive(true);
        pausePanel.SetActive(true);
        settingsPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void BackToPauseMenu()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;

        pauseMenuUI.SetActive(false);
        if (settingsMenuUI != null)
            settingsMenuUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    void SaveGame() { Debug.Log("Saving game... (placeholder)"); }

    void ExitGame()
    {
        Debug.Log("Exiting game...");
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
