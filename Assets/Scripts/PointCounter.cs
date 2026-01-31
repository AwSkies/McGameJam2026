using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;

public class PointCounter : MonoBehaviour
{
    // Singleton Pattern
    public static PointCounter Instance { get; private set; }

    [SerializeField] TMP_Text pointText;

    // Game Score and interface for it
    private int _score;
    public int GamePoints { 
        get { return _score; }

        private set
        {
            _score = value;
            UpdateHUD();
        }
    }

    private @PlayerControls controls;


    // Initialize the Singleton in Awake
    private void Awake()
    {
        controls = new @PlayerControls();
        controls.Player.Points.Enable();
        controls.Player.Points.performed += ctx => AddScore(10); // Example: Add 10 points when the Points action is performed

        // If an instance already exists and it's not this one, destroy this one.
        // This enforces that only one PointCounter exists at a time.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Otherwise, set this as the instance
        Instance = this;
    }

    public void AddScore(int points)
    {
        GamePoints += points; // Add points to the current score
    }

    private void UpdateHUD()
    {
        if (pointText != null)
        {
            pointText.text = GamePoints.ToString();
        }
    }
    
}
