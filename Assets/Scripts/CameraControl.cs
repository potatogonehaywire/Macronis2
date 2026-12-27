using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float speedH = 0.05f;
    public float speedV = 0.05f;

    private float yaw = 0.0f;
    private float pitch = 0.0f;

    void Update () {
        yaw += speedH * Input.GetAxis("Mouse X");
        pitch -= speedV * Input.GetAxis("Mouse Y");

        yaw = Mathf.Clamp(yaw, -50f, 50f);
        pitch = Mathf.Clamp(pitch, -35f, 20f);

        transform.eulerAngles = new Vector3(pitch, yaw, 0.0f);
    }
}
