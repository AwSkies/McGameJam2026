using UnityEngine;

public class Fist : Tool
{
    public override void Use()
    {
        BoxCollider collider = GetComponent<BoxCollider>();
        collider.enabled = true;

        // TODO: punch animation
        Debug.Log("Used fist");
        // TODO: disable collider at end of punch animation
        collider.enabled = false;
    }
}