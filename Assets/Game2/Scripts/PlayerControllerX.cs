using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    [Header("Speeds")]
    public float forwardSpeed = 10f;     // constant forward speed
    public float pitchSpeed = 90f;       // how fast we tilt (deg/sec)

    float v; // vertical input

    void Update()
    {
        // 1) Read input
        v = Input.GetAxis("Vertical"); // W/S or Up/Down

        // 2) Constant forward movement (along Z axis)
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime, Space.Self);

        // 3) Rotate nose up/down based on input
        float pitch = -v * pitchSpeed * Time.deltaTime; // Up key = nose up
        transform.Rotate(pitch, 0f, 0f, Space.Self);
    }
}
