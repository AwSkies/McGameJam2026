using UnityEngine;

public class Fist : Tool
{
    public override void Use()
    {
        base.Use();
        
        Collider collider = GetComponent<Collider>();
        collider.enabled = true;
        attacking = true;

        // TODO: punch animation
        Debug.Log("Used fist");
        // TODO: disable collider and attacking at end of punch animation
        collider.enabled = false;
        attacking = false;
    }
}
