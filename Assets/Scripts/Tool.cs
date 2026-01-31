using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public abstract class Tool : MonoBehaviour
{
    [SerializeField]
    protected float knockback;
    [SerializeField]
    protected float windupThreshold;
    [SerializeField]
    protected float windupMax;
    [SerializeField]
    protected Vector3 windupOffset;
    [SerializeField]
    protected float baseThrowForce;
    [SerializeField]
    protected float baseVelocityFactor;

    protected Rigidbody rb;

    protected bool held;
    protected Vector3 heldBasepoint;
    protected bool charging;
    protected float windupAmount;
    protected bool attacking;
    protected bool thrown;

    /// <summary>Perform tool action.</summary>
    public abstract void Use();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        charging = false;
        attacking = false;
        held = false;
        thrown = false;
    }

    void Update()
    {
        if (charging)
        {
            windupAmount += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(heldBasepoint, heldBasepoint + windupOffset, windupAmount / windupMax);
            Debug.Log(Vector3.Lerp(heldBasepoint, heldBasepoint + windupOffset, windupAmount / windupMax));
        }
    }

    public bool PickUp(Vector3 basepoint, Transform parentTransform)
    {
        // Do not get picked up if already held
        if (held)
            return false;

        heldBasepoint = basepoint;

        held = true;

        gameObject.layer = LayerMask.NameToLayer("Held");
        // Transform tool to held basepoint, facing the correct direction
        transform.parent = parentTransform;
        transform.localPosition = heldBasepoint;
        transform.localEulerAngles = Vector3.zero;

        rb.useGravity = false;
        rb.isKinematic = true;
        return true;
    }

    public void WindUp()
    {
        windupAmount = 0;
        charging = true;
    }

    public bool Throw(Vector3 direction)
    {
        if (!charging)
            return false;

        charging = false;

        // Cancel windup if not held for long enough
        if (windupAmount < windupThreshold)
        {
            // Return to basepoint
            transform.localPosition = heldBasepoint;
            return false;
        }

        attacking = true;
        thrown = true;
        transform.parent = null;
        gameObject.layer = LayerMask.NameToLayer("Default");

        rb.useGravity = true;
        rb.isKinematic = false;
        rb.AddForce(baseThrowForce * Mathf.Clamp(windupAmount / windupMax, 0, 1) * direction.normalized);
        return true;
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
