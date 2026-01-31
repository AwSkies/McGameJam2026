using UnityEditor;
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

    private Tool [] tools = new Tool[2];

    public Tool tool;
    public Transform player, rightHandContainer, leftHandContainer, playerCam;

    public float pickUpRange;

    public bool [] handsFull = new bool[2];

    public bool performed = false;

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void ClickStarted(InputAction.CallbackContext ctx, int index)
    {

    }

    private void ClickCanceled(InputAction.CallbackContext ctx, int index)
    {

            if (performed == false)
            {
                if (handsFull[index] == false)
                {
                    Swing(index);
                }
                else if (Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit raycastHit, pickUpRange))
                {
                    PickUp(index);
                }
                else
                {
                    Swing(index);
                }
            }
            else
            {
                Drop(index);
                performed = false;
            }
    }

    private void ClickPerformed(InputAction.CallbackContext ctx, int index)
    {
        performed = true;

    }


    private void Awake()
    {
        //Bind controls
        controls = new @PlayerControls();

        

        //controls.Player.LeftHand.started += ctx => ClickStarted(ctx, 0);
        controls.Player.LeftHand.canceled += ctx => ClickCanceled(ctx, 0);
        controls.Player.LeftHand.performed += ctx => ClickPerformed(ctx, 0);
        //controls.Player.RightHand.started += ctx => ClickStarted(ctx, 1);
        controls.Player.RightHand.canceled += ctx => ClickCanceled(ctx, 1);
        controls.Player.RightHand.performed += ctx => ClickPerformed(ctx, 1);
    }

    private void PickUp(int index)
    {
        Debug.Log(index + " Pickup");
    }

    private void Drop(int index)
    {
        Debug.Log(index + " Dropped");
    }

    private void Swing(int index)
    {
        Debug.Log(index + " Punch");
    }
}
