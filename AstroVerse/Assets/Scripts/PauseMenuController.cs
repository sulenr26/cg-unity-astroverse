using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject settingsPanel;
    public GameObject hudCanvas;

    public PlayerMovement playerMovement;
    public MouseLook mouseLook;
    public PlanetInteraction planetInteraction;

    private bool isPaused = false;

    private bool movementWasEnabled;
    private bool mouseLookWasEnabled;
    private bool interactionWasEnabled;
    private bool hudWasActive;

    private bool previousCursorVisible;
    private CursorLockMode previousCursorLock;

    void Start()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;

        previousCursorVisible = Cursor.visible;
        previousCursorLock = Cursor.lockState;

        if (playerMovement != null)
        {
            movementWasEnabled = playerMovement.enabled;
            playerMovement.enabled = false;
        }

        if (mouseLook != null)
        {
            mouseLookWasEnabled = mouseLook.enabled;
            mouseLook.enabled = false;
        }

        if (planetInteraction != null)
        {
            interactionWasEnabled = planetInteraction.enabled;
            planetInteraction.enabled = false;
        }

        if (hudCanvas != null)
        {
            hudWasActive = hudCanvas.activeSelf;
            hudCanvas.SetActive(false);
        }

        pausePanel.SetActive(true);
        settingsPanel.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;

        if (hudCanvas != null)
            hudCanvas.SetActive(hudWasActive);

        if (playerMovement != null)
            playerMovement.enabled = movementWasEnabled;

        if (mouseLook != null)
            mouseLook.enabled = mouseLookWasEnabled;

        if (planetInteraction != null)
            planetInteraction.enabled = interactionWasEnabled;

        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}