using UnityEngine;

public abstract class Tool : MonoBehaviour
{
    [SerializeField]
    public float knockback;

    private float windupAmount;
    protected bool attacking;

    /// <summary>Perform tool action.</summary>
    public abstract void Use();

    public void Windup(float amount)
    {
        windupAmount = amount;
        // TODO: Lerp to the windup position based on the amount
    }

    public void Throw()
    {
        attacking = true;
        // TODO: Apply force to object based on windup amount
    }

    void OnCollisionEnter(Collision collision)
    {
        Hittable hittable = collision.gameObject.GetComponent<Hittable>();
        if (hittable != null && attacking)
        {
            // TODO: calculate knockback based on object speed at time of collision
            collision.gameObject.GetComponent<Hittable>().Hit(knockback);
        }
    }
}
