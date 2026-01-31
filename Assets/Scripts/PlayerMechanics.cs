using UnityEngine;

public class PlayerMechanics : MonoBehaviour
{
    private @PlayerControls controls;
    
    [SerializeField]
    private Transform leftHandPosition;
    [SerializeField]
    private Transform rightHandPosition;

    private Tool rightHand;
    private Tool leftHand;

    void Update()
    {
        // TODO: Use tool in hand on click

        // TODO: Pick up tool if being looked at and hand is empty

        // TODO: Wind up tool while being held

        // TODO: Throw tool on release
    }
}