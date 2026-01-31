using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class Tool : MonoBehaviour
{
    [SerializeField]
    private float knockback;

    private Rigidbody rb;

    private bool held;
    private Transform heldTransform;
    private Vector3 heldBasepoint;
    private float windupAmount;
    protected bool attacking;

    /// <summary>Perform tool action.</summary>
    public abstract void Use();

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void PickUp(Vector3 basepoint, Transform transform)
    {
        heldBasepoint = basepoint;
        heldTransform = transform;
        // TODO: Child to transform
        // TODO: Transform local position to basepoint
    }

    public void Windup(float amount)
    {
        windupAmount = amount;
        // TODO: Lerp to the windup position based on the amount
    }

    public void Throw(Vector3 direction)
    {
        // TODO: Cancel windup if windup isn't held for long enough
        attacking = true;
        // TODO: Unchild to heldTransform
        // TODO: Apply force to object based on windup amount
    }

    void OnCollisionEnter(Collision collision)
    {
        Hittable hittable = collision.gameObject.GetComponent<Hittable>();
        if (hittable != null && attacking)
        {
            // TODO: calculate knockback based on object speed at time of collision
            collision.gameObject.GetComponent<Hittable>().Hit(knockback, rb.linearVelocity);
        }
    }
}
