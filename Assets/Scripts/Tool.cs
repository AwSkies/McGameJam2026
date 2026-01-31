using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class Tool : MonoBehaviour
{
    [SerializeField]
    private float knockback;
    [SerializeField]
    private float windupThreshold;
    [SerializeField]
    private float windupMax;
    [SerializeField]
    private Vector3 windupOffset;
    [SerializeField]
    private float baseThrowForce;
    [SerializeField]
    private float baseVelocityFactor;

    private Rigidbody rb;

    private bool held;
    private Vector3 heldBasepoint;
    private float windupAmount;
    protected bool attacking;
    private bool thrown;

    /// <summary>Perform tool action.</summary>
    public abstract void Use();

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        attacking = false;
        held = false;
        thrown = false;
    }

    public void PickUp(Vector3 basepoint, Transform parentTransform)
    {
        // Do not get picked up if already held
        if (held)
            return;
        
        heldBasepoint = basepoint;
        
        held = true;
        // Transform tool to held basepoint, facing the correct direction
        transform.parent = parentTransform;
        transform.localPosition = heldBasepoint;
        transform.localEulerAngles = Vector3.zero;
    }

    public void Windup(float amount)
    {
        windupAmount = amount;
        transform.localPosition = Vector3.Lerp(heldBasepoint, windupOffset, amount / windupMax);
    }

    public void Throw(Vector3 direction)
    {
        // Cancel windup if not held for long enough
        if (windupAmount < windupThreshold)
        {
            // Return to basepoint
            transform.localPosition = heldBasepoint;
            return;
        }
        
        attacking = true;
        thrown = true;
        transform.parent = null;
        rb.AddForce(baseThrowForce * Mathf.Clamp(windupAmount / windupMax, 0, 1) * direction.normalized);
    }

    void OnCollisionEnter(Collision collision)
    {
        Hittable hittable = collision.gameObject.GetComponent<Hittable>();
        if (hittable != null && attacking)
        {
            float velocityFactor = thrown ? baseVelocityFactor * rb.linearVelocity.magnitude : 1;
            collision.gameObject.GetComponent<Hittable>().Hit(knockback * velocityFactor, rb.linearVelocity);
        }
    }
}
