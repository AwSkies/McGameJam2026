using UnityEngine;
using UnityEngine.Audio; // Required for AudioMixer
using UnityEngine.UI;    // Required for UI elements like Sliders/Toggles

public class StartMenu : MonoBehaviour
{
    public AudioMixer audioMixer; 

    // Menu References
    public GameObject startMenu; 
    public GameObject optionMenu;
    public GameObject HUD;


    private @PlayerControls controls;


    private bool isPaused = true;

    private void Awake()
    {
        InitControls();

        // Pause the game immediately upon starting
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (startMenu != null)
        {
            startMenu.SetActive(true);
        }

        if (optionMenu != null)
        {
            optionMenu.SetActive(false);
        }

        if (HUD != null)
        {
            HUD.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resume normal time
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (startMenu != null)
        {
            startMenu.SetActive(false); // Hide the start menu
        }

        if (optionMenu != null)
        {
            optionMenu.SetActive(false);
        }

        if (HUD != null)
        {
            HUD.SetActive(true);
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freeze time

        if (optionMenu != null)
        {
            optionMenu.SetActive(true); // Show the menu
            
            // Optional: Unlock cursor so player can click buttons
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (HUD != null)
        {
            HUD.SetActive(false);
        }
    }

    public void QuitGame()
    {
        // This log helps you verify the button worked, even if the window doesn't close immediately
        Debug.Log("Game is quitting...");

        // This command quits the application in a built game (Windows/Mac/Linux executable)
        Application.Quit();

        // This directive allows the button to stop the game when running inside the Unity Editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void ToggleGame()
    {
            if (isPaused == true)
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

    public void SetVolume(float volume)
    {
        // Logarithmic conversion is better for audio sliders (Slider value -80 to 0)
        // or simple linear if your mixer is set up that way.
        audioMixer.SetFloat("MasterVolume", volume); 
    }

    public void SetQuality(int qualityIndex)
    {
        // 0 = Low, 1 = Medium, 2 = High, etc. (Matches Project Settings > Quality)
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
}