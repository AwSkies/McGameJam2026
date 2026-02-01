using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioMixer audioMixer; 

    [Header("Menu References")]
    public GameObject startMenu; 
    public GameObject optionMenu;
    public GameObject tutorialMenu; // <--- NEW: Reference for the Tutorial Panel
    public GameObject HUD;

    private @PlayerControls controls;
    private bool isPaused = true;

    private void Awake()
    {
        InitControls();

        // 1. Initial State: Game Frozen, Cursor Visible
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 2. Ensure only Start Menu is visible initially
        if (startMenu != null) startMenu.SetActive(true);
        if (optionMenu != null) optionMenu.SetActive(false);
        if (tutorialMenu != null) tutorialMenu.SetActive(false); // <--- NEW: Ensure Tutorial is hidden on boot
        if (HUD != null) HUD.SetActive(true);
    }

    // <--- NEW: Call this function from the "Start" button on the Main Menu
    public void OpenTutorial()
    {
        if (startMenu != null)
        {
            startMenu.SetActive(false); // Hide Start Menu
        }

        if (tutorialMenu != null)
        {
            tutorialMenu.SetActive(true); // Show Tutorial Menu
        }
        
        // Note: We do NOT set Time.timeScale to 1 yet. 
        // The game is still "waiting" in the tutorial screen.
    }

    // <--- MODIFIED: Call this function from the "Play/Continue" button on the Tutorial Menu
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resume normal time
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Ensure all menus are closed
        if (startMenu != null) startMenu.SetActive(false);
        if (optionMenu != null) optionMenu.SetActive(false);
        if (tutorialMenu != null) tutorialMenu.SetActive(false); // <--- NEW: Hide Tutorial

        if (HUD != null) HUD.SetActive(true);
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freeze time

        if (optionMenu != null)
        {
            optionMenu.SetActive(true); // Show the pause/options menu
            
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Just in case the tutorial was somehow open, force close it on pause
        if (tutorialMenu != null) tutorialMenu.SetActive(false);

        if (HUD != null) HUD.SetActive(false);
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
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void InitControls()
    {
        controls = new @PlayerControls();
        controls.Player.Menu.Enable();
        controls.Player.Menu.performed += ctx => ToggleGame();
    }

    // --- Settings Helpers ---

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