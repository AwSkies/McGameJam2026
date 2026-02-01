using UnityEngine;

public class BluntWeapon : Tool
{
    public override void Use()
    {
        base.Use();
        Debug.Log("Used blent weapon");
    }
}