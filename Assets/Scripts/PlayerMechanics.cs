using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerMechanics : MonoBehaviour
{
    private @PlayerControls controls;

    [SerializeField]
    private Transform leftHandPosition;
    [SerializeField]
    private Transform rightHandPosition;

    private Tool rightHand;
    private Tool leftHand;

    public Tool tool;
    public Transform player, rightHandContainer, leftHandContainer, playerCam;

    public float pickUpRange;

    public bool lHandFull;
    public bool rHandFull;

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void OnLeftStarted(InputAction.CallbackContext ctx)
    {
        Debug.Log("Left hand started");
        if (lHandFull)
        {
            // TODO: Call tool wind up
        }
    }

    private void OnLeftCanceled(InputAction.CallbackContext ctx)
    {
        Debug.Log("Left hand canceled");
        if (Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit raycastHit, pickUpRange))
        {
            if (!lHandFull)
            {
                PickUpLeft();
            }
            else
            {
                SwingLeft();
            }

        }
    }

    private void OnLeftPerformed(InputAction.CallbackContext ctx)
    {
        Debug.Log("Left hand performed");
        if (lHandFull)
        {
            DropLeft();
        }
    }

    private void OnRightStarted(InputAction.CallbackContext ctx)
    {
        Debug.Log("Right hand started");
        if (rHandFull)
        {
            // TODO: Call tool wind up
        }
    }

    private void OnRightCanceled(InputAction.CallbackContext ctx)
    {
        Debug.Log("Right hand canceled");
        if (Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit raycastHit, pickUpRange))
        {
            if (!rHandFull)
            {
                PickUpRight();
            }
            else
            {
                SwingLeft();
            }

        }
    }

    private void OnRightPerformed(InputAction.CallbackContext ctx)
    {
        Debug.Log("Right hand performed");
        if (rHandFull)
        {
            DropRight();
        }
    }

    private void Awake()
    {
        //Bind controls
        controls = new @PlayerControls();

        controls.Player.LeftHand.started += OnLeftStarted;
        controls.Player.LeftHand.canceled += OnLeftCanceled;
        controls.Player.LeftHand.performed += OnLeftPerformed;
        controls.Player.RightHand.started += OnRightStarted;
        controls.Player.RightHand.canceled += OnRightCanceled;
        controls.Player.RightHand.performed += OnRightPerformed;
    }

    private void PickUpLeft()
    {
        Debug.Log("Lhand Pickup");
    }
    private void PickUpRight()
    {
        Debug.Log("Rhand Pickup");
    }
    private void DropLeft()
    {
        Debug.Log("Lhand Dropped");
    }
    private void DropRight()
    {
        Debug.Log("Rhand Dropped");
    }
    private void SwingLeft()
    {
        Debug.Log("Lhand Punch");
    }
    private void SwingRight()
    {
        Debug.Log("Rhand Punch");
    }
}
