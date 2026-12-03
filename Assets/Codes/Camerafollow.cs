using UnityEngine;
using UnityEngine.InputSystem;

public class Camerafollow : MonoBehaviour
{
    public Transform target;
    public Vector3 normalOffset = new Vector3(0f, 5f, -8f);
    public Vector3 brakeOffset = new Vector3(0f, 4.5f, -6.5f);

    [Header("FOV Settings")]
    public float normalFOV = 60f;
    public float boostFOV = 78f;
    public float brakeFOV = 50f;
    public float fovSmoothTime = 0.35f; // Higher = slower, silkier FOV transitions
    public float offsetSmoothTime = 0.25f;

    [Header("Braking Threshold")]
    public float minBrakeSpeed = 1.5f;

    private Camera cam;
    private Rigidbody targetRb;
    private Vector3 currentOffset;
    private Vector3 offsetVelocity;
    private float fovVelocity;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam != null) cam.fieldOfView = normalFOV;

        currentOffset = normalOffset;

        if (target != null)
        {
            targetRb = target.GetComponent<Rigidbody>();
            transform.position = target.position + currentOffset;
            transform.LookAt(target.position);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        float targetFOV = normalFOV;
        Vector3 desiredOffset = normalOffset;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
            {
                targetFOV = boostFOV;
            }
            else if (Keyboard.current.sKey.isPressed)
            {
                float currentSpeed = targetRb != null ? targetRb.linearVelocity.magnitude : 0f;
                if (currentSpeed > minBrakeSpeed)
                {
                    targetFOV = brakeFOV;
                    desiredOffset = brakeOffset;
                }
            }
        }

        // SmoothDamp creates a natural ease-in / ease-out curve with zero harsh snapping
        currentOffset = Vector3.SmoothDamp(currentOffset, desiredOffset, ref offsetVelocity, offsetSmoothTime);
        transform.position = target.position + currentOffset;

        if (cam != null)
        {
            cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, targetFOV, ref fovVelocity, fovSmoothTime);
        }
    }
}
