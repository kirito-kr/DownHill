using UnityEngine;
using UnityEngine.InputSystem;

public class SphereController : MonoBehaviour
{
    public float forwardAcceleration = 25f;
    public float rollTorque = 30f;
    public float steerSpeed = 15f;
    public float brakeStrength = 8f;
    public float fullStopThreshold = 0.5f;
    public float maxAngularSpeed = 50f;

    [Header("Ground Detection")]
    public float groundCheckExtraDistance = 0.15f;

    private Rigidbody rb;
    private SphereCollider sphereCol;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        sphereCol = GetComponent<SphereCollider>();
        rb.maxAngularVelocity = maxAngularSpeed;
    }

    bool IsGrounded()
    {
        // Cast a short ray straight down from the center of the sphere just past its bottom edge
        float radius = sphereCol != null ? sphereCol.radius * transform.lossyScale.y : 0.5f;
        return Physics.Raycast(transform.position, Vector3.down, radius + groundCheckExtraDistance);
    }

    void FixedUpdate()
    {
        if (Keyboard.current == null) return;

        bool grounded = IsGrounded();
        bool isBraking = Keyboard.current.sKey.isPressed;

        // Only brake and cancel gravity when actually touching the road!
        if (isBraking && grounded)
        {
            rb.AddForce(-Physics.gravity, ForceMode.Acceleration);

            if (rb.linearVelocity.magnitude <= fullStopThreshold)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            else
            {
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, brakeStrength * Time.fixedDeltaTime);
                rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, brakeStrength * Time.fixedDeltaTime);
            }
        }
        else if (Keyboard.current.wKey.isPressed && grounded)
        {
            // W: Accelerate forward and roll only while touching the road
            rb.AddForce(Vector3.forward * forwardAcceleration, ForceMode.Acceleration);
            rb.AddTorque(Vector3.right * rollTorque, ForceMode.Acceleration);
        }

        // A & D: Steer left and right (allowed in air or on ground unless locked by ground brake)
        if (!(isBraking && grounded))
        {
            float horizontal = 0f;
            if (Keyboard.current.aKey.isPressed) horizontal = -1f;
            if (Keyboard.current.dKey.isPressed) horizontal = 1f;

            if (horizontal != 0f)
            {
                rb.AddForce(Vector3.right * horizontal * steerSpeed, ForceMode.Acceleration);
                rb.AddTorque(Vector3.back * horizontal * steerSpeed, ForceMode.Acceleration);
            }
        }
    }
}
