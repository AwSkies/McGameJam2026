using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerPhysics : MonoBehaviour
{
    public static PlayerPhysics instance;

    [SerializeField]
    private PlayerMovement playerMovement;
    [SerializeField]
    public Transform playerCamera;

    private Rigidbody rb;

    void Start()
    {
        instance = this;
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    public void DisableControl()
    {
        playerMovement.enabled = false;
        rb.isKinematic = false;
    }

    public void EnableControl()
    {
        playerMovement.enabled = true;
        rb.isKinematic = true;
    }

    public void Force(Vector3 force)
    {
        rb.AddForce(Vector3.down);
    }

    public void SingleForce(Vector3 force, float controlTimeout)
    {
        DisableControl();
        rb.AddForce(force, ForceMode.Impulse);
        Invoke(nameof(EnableControl), controlTimeout);
    }
}