using UnityEngine;

public class FireExtinguisher : Tool
{
    [SerializeField]
    private GameObject particles;
    [SerializeField]
    private float propulsionForce;

    private bool on;

    void Start()
    {
        particles.SetActive(false);
    }

    private void Toggle()
    {
        if (on)
        {
            on = false;
            // PlayerPhysics.instance.EnableControl();
        }
        else
        {
            on = true;
            // PlayerPhysics.instance.DisableControl();
        }
        particles.SetActive(on);
    }

    public override void Use()
    {
        // Toggle();
        PlayerPhysics.instance.SingleForce(-propulsionForce * PlayerPhysics.instance.playerCamera.forward, 1f);
        Debug.Log(-propulsionForce * PlayerPhysics.instance.playerCamera.forward);
    }

    public new void Update()
    {
        base.Update();

        // if (on)
        // {
        //     PlayerPhysics.instance.Force(-propulsionForce * PlayerPhysics.instance.playerCamera.forward);
        // }
    }

    public new void WindUp()
    {
        base.WindUp();
        if (on)
        {
            Toggle();
        }
    }
}
