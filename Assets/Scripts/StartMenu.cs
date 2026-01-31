using UnityEngine;

public class StartMenu : MonoBehaviour
{
    // Make sure to drag your UI Panel into this slot in the Inspector
    public GameObject startMenu; 

    void Start()
    {
        // Pause the game immediately upon starting
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (startMenu != null)
        {
            startMenu.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f; // Resume normal time

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (startMenu != null)
        {
            startMenu.SetActive(false); // Hide the start menu
        }
    }

    public void QuitGame()
    {
        // This log helps you verify the button worked, even if the window doesn't close immediately
        Debug.Log("Quit Game button pressed.");

        // This command quits the application in a built game (Windows/Mac/Linux executable)
        Application.Quit();

        // This directive allows the button to stop the game when running inside the Unity Editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}