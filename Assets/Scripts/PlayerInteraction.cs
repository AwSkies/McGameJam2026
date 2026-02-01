using System;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField]
    private PointCounter score;
    [SerializeField]
    private Transform playerCamera;

    [SerializeField]
    private float pickupDistance;

    private @PlayerControls controls;

    void OnInteract(InputAction.CallbackContext ctx)
    {
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, pickupDistance))
        {
            Item item = hit.collider.GetComponent<Item>();
            if (item != null)
            {
                score.AddScore(item.points);
                Destroy(item.gameObject);
            }
        }
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    void Awake()
    {
        controls = new @PlayerControls();
        controls.Player.Interact.performed += OnInteract;
    }
}