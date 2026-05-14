using UnityEngine;

public class CameraManagement : MonoBehaviour
{
    public Transform player;
    private float z = -10;

    private void Update()
    {
        Vector3 finalcamera = player.position;
        finalcamera.z = z;

        transform.position = finalcamera;

    }
}
