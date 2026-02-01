using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Animator))]
public abstract class Tool : MonoBehaviour
{
    [SerializeField]
    protected float knockback;
    [SerializeField]
    protected float damage;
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
    protected Animator animator;

    protected bool held;
    protected Vector3 handBasepoint;
    protected bool charging;
    protected float windupAmount;
    protected bool attacking;
    protected bool thrown;

    /// <summary>Perform tool action.</summary>
    public virtual void Use()
    {
        animator.Play("Use", animator.GetLayerIndex("Use Layer"));
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;
        animator.enabled = false;
        
        charging = false;
        attacking = false;
        held = false;
        thrown = false;
    }

    public void Update()
    {
        if (charging)
        {
            windupAmount += Time.deltaTime;
            transform.parent.localPosition = Vector3.Lerp(handBasepoint, handBasepoint + windupOffset, windupAmount / windupMax);
        }
    }

    public bool PickUp(Transform parentTransform)
    {
        // Do not get picked up if already held
        if (held)
            return false;

        held = true;

        gameObject.layer = LayerMask.NameToLayer("Held");
        animator.enabled = true;
        // Transform tool to held basepoint, facing the correct direction
        transform.parent = parentTransform;
        handBasepoint = parentTransform.localPosition;
        transform.localPosition = Vector3.zero;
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
            transform.localPosition = Vector3.zero;
            return false;
        }

        attacking = true;
        thrown = true;
        Transform parent = transform.parent;
        transform.parent = null;
        parent.localPosition = handBasepoint;
        gameObject.layer = LayerMask.NameToLayer("Default");

        animator.enabled = false;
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
