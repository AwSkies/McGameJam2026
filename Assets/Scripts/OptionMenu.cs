using UnityEngine;
using UnityEngine.Audio; // Required for AudioMixer
using UnityEngine.UI;    // Required for UI elements like Sliders/Toggles
using TMPro;            // Use this if you are using TextMeshPro Dropdowns

public class OptionMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioMixer audioMixer; 

    public GameObject optionMenu;


    public void Start()
    {
        if (optionMenu != null)
        {
            optionMenu.SetActive(false);
        }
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
