using UnityEngine;
/// <summary>
/// Main script for Car
/// </summary>
public class CarScript : MonoBehaviour
{
    public Rigidbody rb;

    public OVRInput.RawAxis1D Drive;
    public OVRInput.RawButton Break;

    public float Speed;
    public float TurningSpeed;

    void FixedUpdate()
    {
        // move relative to the forward vector
        Vector3 movement = transform.forward * OVRInput.Get(Drive)  * Speed * Time.deltaTime;
        rb.MovePosition(rb.position + movement);

        // steering input
        Vector2 Steering = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        // ammount were turning by
        float turning = Steering.x * TurningSpeed * Time.deltaTime;
        Quaternion TurnRotatation = Quaternion.Euler (0f, turning, 0f);
        rb.MoveRotation(rb.rotation * TurnRotatation);
    }
}
