using UnityEngine;

public class Fist : Tool
{
    new Collider collider;
    
    void Start()
    {
        collider = GetComponent<Collider>();
    }
    
    public override void Use()
    {
        collider.enabled = true;
        attacking = true;

        base.Use();

        Invoke(nameof(DisableCollision), animator.GetCurrentAnimatorStateInfo(animator.GetLayerIndex("Use Layer")).length);
    }

    public void DisableCollision()
    {
        collider.enabled = false;
        attacking = false;
    }
}
