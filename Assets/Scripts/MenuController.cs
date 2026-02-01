using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro; // <--- NEW: Required for TextMeshPro

public class StartMenu : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioMixer audioMixer; 

    [Header("Menu References")]
    public GameObject startMenu; 
    public GameObject optionMenu;
    public GameObject tutorialMenu;
    public GameObject HUD;

    [Header("Timer Settings")] // <--- NEW SECTION
    public TMP_Text timerText; // Drag your UI Text (TMP) here
    public float startTimeInSeconds = 120f; // Default 60 seconds
    private float currentTime;
    private bool isTimerRunning = false;

    private @PlayerControls controls;
    private bool isPaused = true;

    private void Awake()
    {
        InitControls();
        
        // <--- NEW: Initialize Timer
        currentTime = startTimeInSeconds;
        UpdateTimerUI();

        // 1. Initial State: Game Frozen, Cursor Visible
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 2. Ensure only Start Menu is visible initially
        if (startMenu != null) startMenu.SetActive(true);
        if (optionMenu != null) optionMenu.SetActive(false);
        if (tutorialMenu != null) tutorialMenu.SetActive(false);
        if (HUD != null) HUD.SetActive(true);
    }

    // <--- NEW: Update loop to handle countdown
    private void Update()
    {
        // Only count down if the game is NOT paused and the timer is flagged as running
        if (!isPaused && isTimerRunning)
        {
            if (currentTime > 0)
            {
                currentTime -= Time.deltaTime;
                UpdateTimerUI();
            }
            else
            {
                // Time has run out
                currentTime = 0;
                UpdateTimerUI();
                HandleGameOver(); 
            }
        }
    }

    public void OpenTutorial()
    {
        if (startMenu != null) startMenu.SetActive(false);
        if (tutorialMenu != null) tutorialMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        // <--- NEW: If we are restarting after a Game Over, reset the timer
        if (currentTime <= 0)
        {
            currentTime = startTimeInSeconds;
            UpdateTimerUI();
        }

        isTimerRunning = true; // <--- NEW: Start the timer
        isPaused = false;
        Time.timeScale = 1f; 
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (startMenu != null) startMenu.SetActive(false);
        if (optionMenu != null) optionMenu.SetActive(false);
        if (tutorialMenu != null) tutorialMenu.SetActive(false);

        if (HUD != null) HUD.SetActive(true);
    }

    public void PauseGame()
    {
        isPaused = true;
        isTimerRunning = false; // <--- NEW: Stop timer logic explicitly
        Time.timeScale = 0f; 

        if (optionMenu != null)
        {
            optionMenu.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (tutorialMenu != null) tutorialMenu.SetActive(false);
        if (HUD != null) HUD.SetActive(false);
    }

    // <--- NEW: Helper function to show Game Over state
    private void HandleGameOver()
    {
        Debug.Log("Time is up! Game Over.");
        isPaused = true;
        isTimerRunning = false;
        Time.timeScale = 0f;
        
        // Unlock cursor so player can click buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Bring back the Start Menu (or you could make a specific "GameOverMenu")
        if (startMenu != null) startMenu.SetActive(true);
        if (HUD != null) HUD.SetActive(false);
    }

    // <--- NEW: Updates the visual text
    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            // Formats to 00:00
            float minutes = Mathf.FloorToInt(currentTime / 60);
            float seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Game is quitting...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void ToggleGame()
    {
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    private void InitControls()
    {
        controls = new @PlayerControls();
        controls.Player.Menu.Enable();
        controls.Player.Menu.performed += ctx => ToggleGame();
    }

    public void SetVolume(float volume)
    {
        if(audioMixer) audioMixer.SetFloat("MasterVolume", volume); 
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
}