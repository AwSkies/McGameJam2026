using UnityEngine;

public class BatteringWeapon : Tool
{
    public override void Use()
    {
        base.Use();
        Debug.Log("Used blent weapon");
    }
}
