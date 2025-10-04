using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    [Header("Spin Speed (degrees per second)")]
    public float spinSpeed = 1000f;

    void Update()
    {
        // Rotate endlessly around the Z axis
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);
    }
}
