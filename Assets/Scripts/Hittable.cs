using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Hittable : MonoBehaviour
{   
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void Hit(float knockback, Vector3 direction)
    {
        // TODO: Get hit and ragdoll, apply force based on knockback value
    }
}
