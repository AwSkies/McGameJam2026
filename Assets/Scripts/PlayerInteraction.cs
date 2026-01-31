using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField]
    private Transform camera;

    [SerializeField]
    private float pickupDistance;
    
    private @PlayerControls controls;

    void Start()
    {
        controls = new @PlayerControls();
        controls.Player.Interact.performed += ctx =>
        {
            Physics.Raycast(camera.position, camera.forward, out RaycastHit hit);
            Item item = hit.collider.GetComponent<Item>();
            if (item != null)
            {
                // TODO: add `item.points` to score
            }
        };
    }
}