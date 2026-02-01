using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerMechanics : MonoBehaviour
{
    private @PlayerControls controls;

    [SerializeField]
    private Transform[] handPos = new Transform[2];

    [SerializeField]
    private LayerMask layerMask;

    private Tool[] tools = new Tool[2];

    public Transform player, playerCam;

    public float pickUpRange;

    public bool[] handsFull = new bool[2];

    public bool performed = false;

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    [SerializeField]
    private GameObject[] fists = new GameObject[2];

    private void spawnAndPickupFist(int index)
    {
        GameObject fist = Instantiate(fists[index], Vector3.down * 100, Quaternion.identity);
        Tool tool = fist.GetComponent<Tool>();
        tool.PickUp(handPos[index].localPosition, transform);
        tools[index] = tool;
    }

    private void ClickStarted(InputAction.CallbackContext ctx, int index)
    {

    }

    private void ClickCanceled(InputAction.CallbackContext ctx, int index)
    {
        //Tapped
        if (performed == false)
        {
            //If hand has item use item
            if (handsFull[index] == true)
            {
                tools[index].Use();
            }
            //If hand has no item shoot raycast to detect item on grounf
            else if (Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit raycastHit, pickUpRange, layerMask))
            {
                Tool hitTool = raycastHit.collider.gameObject.GetComponent<Tool>();
                //If tool detected
                if (hitTool != null && hitTool.PickUp(handPos[index].localPosition, transform))
                {
                    //Delete hand and replace with tool
                    Destroy(tools[index].gameObject);
                    tools[index] = hitTool;
                    handsFull[index] = true;
                }
                else
                {
                    //Use fist
                    tools[index].Use();
                }
            }
            else
            {
                //Use fist
                tools[index].Use();
            }
        }
        //Mb held
        else
        {
            //Hand has item
            if (handsFull[index] == true)
            {
                //Throw item
                if (tools[index].Throw(playerCam.forward))
                {
                    //Replace with fists
                    spawnAndPickupFist(index);
                    handsFull[index] = false;
                }
            }
            //No item
            else
            {
                //Swing fist
                tools[index].Use();
            }

            performed = false;
        }
    }

    private void ClickPerformed(InputAction.CallbackContext ctx, int index)
    {
        performed = true;
        if (handsFull[index])
            tools[index].WindUp();
    }

    private void Start()
    {
        spawnAndPickupFist(0);
        spawnAndPickupFist(1);

        handsFull[0] = false;
        handsFull[1] = false;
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
