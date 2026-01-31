using UnityEngine;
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

    private void Start()
    {
        //Bind controls
        controls = new @PlayerControls();

        
    }

    private void Awake()
    {
         // TODO: Pick up item if being looked at and press interact button (E)
        controls.Player.LeftHand.performed += ctx =>
        {

            if (ctx.interaction is PressInteraction)
            {
                if (Physics.Raycast(playerCam.position, playerCam.forward,
                    out RaycastHit raycastHit, pickUpRange))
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
            if (ctx.interaction is HoldInteraction)
            {
                if (lHandFull)
                {
                    DropLeft();
                }
            }
            else
            {
                SwingLeft();
            }
            
        };
        controls.Player.RightHand.performed += ctx =>
        {
            /*
            if (ctx.Interaction is Press)
            {
                if (Physics.Raycast(playerCam.position, playerCam.forward,
                    out RaycastHit raycastHit, pickUpRange))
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
            if (ctx.Interaction is Hold)
            {
                if (rHandFull)
                {
                    DropRight();
                }
            }
            else
            {
                SwingRight();
            }
            */
        };

    }
    void Update()
    {
       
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
