using UnityEngine;

public class Fist : Tool
{
    public override void Use()
    {
        base.Use();
        
        Collider collider = GetComponent<Collider>();
        collider.enabled = true;

        // TODO: punch animation
        Debug.Log("Used fist");
        // TODO: disable collider at end of punch animation
        collider.enabled = false;
    }
}
