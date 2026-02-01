using UnityEngine;

public class PlayerOrientation : MonoBehaviour
{
    private Transform playerCamera;

    void Start()
    {
        playerCamera = Camera.main.transform;
    }

    void Update()
    {
        // Set horizontal rotation to follow main camera
        if (Camera.main != null)
        {
            float cameraYaw = playerCamera.transform.eulerAngles.y;
            transform.rotation = Quaternion.Euler(0, cameraYaw, 0);
        }
    }
}