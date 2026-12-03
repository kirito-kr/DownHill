using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    private float horizontalInput, verticalInput;
    private float currentSteerAngle, currentbreakForce;
    private bool isDrifting;
    private float driftDirection;
    private float currentMotorForce;
    private float currentspeed;
    private Rigidbody rb;
    private AudioSource carAudio;

    // Settings
    [SerializeField] private float minMotorForce = 600f;
    [SerializeField] private float maxMotorForce = 4500f; // Increased to compensate for 2 driven wheels instead of 4
    [SerializeField] private float accelerationRate = 1200f;
    [SerializeField] private float maxSpeed = 60f;
    [SerializeField] private float breakForce = 3000f;
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 0.25f;
    [SerializeField] private float PitchFromCar;
    [SerializeField] private float maxSteerAngle = 35f;
    [SerializeField] private float highSpeedSteerAngle = 15f; 
    [SerializeField] private float downforce = 100f;          
    [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.5f, 0f);

    // Arcade Tap-to-Drift Settings
    [Header("Drift Settings")]
    [SerializeField] private float normalRearGrip = 1.5f;
    [SerializeField] private float driftRearGrip = 0.25f;
    [SerializeField] private float driftInitiateKick = 3500f;
    [SerializeField] private float driftSustainForce = 2200f;
    [SerializeField] private float driftForwardBoost = 1600f;
    [SerializeField] private float minDriftSpeed = 8f;
    [SerializeField] private float driftSlipThreshold = 0.35f;
    [SerializeField] private TrailRenderer rearLeftTrail;
    [SerializeField] private TrailRenderer rearRightTrail;
    [SerializeField] private ParticleSystem rearLeftSmoke;
    [SerializeField] private ParticleSystem rearRightSmoke;

    // Wheel Colliders
    [SerializeField] private WheelCollider frontLeftWheelCollider, frontRightWheelCollider;
    [SerializeField] private WheelCollider rearLeftWheelCollider, rearRightWheelCollider;

    // Wheels
    [SerializeField] private Transform frontLeftWheelTransform, frontRightWheelTransform;
    [SerializeField] private Transform rearLeftWheelTransform, rearRightWheelTransform;

    private WheelFrictionCurve rearLeftFriction, rearRightFriction;

    private void Start() {
        rb = GetComponent<Rigidbody>();
        carAudio = GetComponent<AudioSource>();
        rb.centerOfMass += centerOfMassOffset;

        rearLeftFriction = rearLeftWheelCollider.sidewaysFriction;
        rearRightFriction = rearRightWheelCollider.sidewaysFriction;
    }

    private void Update() {
        GetInput();
        EngineSound();
    }

    private void FixedUpdate() {
        HandleMotor();
        HandleSteering();
        HandleDrift();
        AddDownforce();
        UpdateWheels();
    }

    private void GetInput() {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space)) {
            if (!isDrifting && rb.linearVelocity.magnitude >= minDriftSpeed && Mathf.Abs(horizontalInput) > 0.1f) {
                StartDrift(Mathf.Sign(horizontalInput));
            } else if (isDrifting) {
                StopDrift();
            }
        }
    }

    private void StartDrift(float direction) {
        isDrifting = true;
        driftDirection = direction;

        Vector3 rearPosition = (rearLeftWheelTransform.position + rearRightWheelTransform.position) * 0.5f;
        Vector3 kickDir = -transform.right * driftDirection;
        rb.AddForceAtPosition(kickDir * driftInitiateKick, rearPosition, ForceMode.Impulse);
    }

    private void StopDrift() {
        isDrifting = false;
        driftDirection = 0f;
    }

    private void HandleMotor() {
        if (Mathf.Abs(verticalInput) > 0.01f) {
            currentMotorForce = Mathf.MoveTowards(currentMotorForce, maxMotorForce, accelerationRate * Time.fixedDeltaTime);
        } else {
            currentMotorForce = minMotorForce;
        }

        // Front wheels receive zero motor torque in RWD
        frontLeftWheelCollider.motorTorque = 0f;
        frontRightWheelCollider.motorTorque = 0f;

        // Rear-Wheel Drive (RWD): power goes strictly to the rear wheels
        if (rb.linearVelocity.magnitude < maxSpeed) {
            rearLeftWheelCollider.motorTorque = verticalInput * currentMotorForce;
            rearRightWheelCollider.motorTorque = verticalInput * currentMotorForce;
        } else {
            rearLeftWheelCollider.motorTorque = 0f;
            rearRightWheelCollider.motorTorque = 0f;
        }

        if (!isDrifting && Mathf.Abs(verticalInput) < 0.01f) {
            currentbreakForce = breakForce * 0.15f;
        } else {
            currentbreakForce = 0f;
        }

        ApplyBreaking();
    }

    private void ApplyBreaking() {
        frontRightWheelCollider.brakeTorque = currentbreakForce;
        frontLeftWheelCollider.brakeTorque = currentbreakForce;
        rearLeftWheelCollider.brakeTorque = currentbreakForce;
        rearRightWheelCollider.brakeTorque = currentbreakForce;
    }

    private void HandleSteering() {
        float speedFactor = Mathf.Clamp01(rb.linearVelocity.magnitude / maxSpeed);
        float allowedSteerAngle = Mathf.Lerp(maxSteerAngle, highSpeedSteerAngle, speedFactor);
        
        if (isDrifting) {
            allowedSteerAngle = maxSteerAngle;
        }

        currentSteerAngle = allowedSteerAngle * horizontalInput;
        frontLeftWheelCollider.steerAngle = currentSteerAngle;
        frontRightWheelCollider.steerAngle = currentSteerAngle;
    }

    private void HandleDrift() {
        if (isDrifting && (rb.linearVelocity.magnitude < minDriftSpeed || verticalInput <= 0.05f)) {
            StopDrift();
        }

        if (isDrifting) {
            rearLeftFriction.stiffness = driftRearGrip;
            rearRightFriction.stiffness = driftRearGrip;

            Vector3 rearPosition = (rearLeftWheelTransform.position + rearRightWheelTransform.position) * 0.5f;

            float steerFactor = 1f + (horizontalInput * driftDirection * 0.6f);
            Vector3 slideDir = -transform.right * driftDirection * Mathf.Max(0.2f, steerFactor);
            rb.AddForceAtPosition(slideDir * driftSustainForce * verticalInput, rearPosition, ForceMode.Force);

            rb.AddForce(transform.forward * driftForwardBoost * verticalInput, ForceMode.Force);
        } else {
            rearLeftFriction.stiffness = Mathf.Lerp(rearLeftFriction.stiffness, normalRearGrip, Time.fixedDeltaTime * 6f);
            rearRightFriction.stiffness = Mathf.Lerp(rearRightFriction.stiffness, normalRearGrip, Time.fixedDeltaTime * 6f);
        }

        rearLeftWheelCollider.sidewaysFriction = rearLeftFriction;
        rearRightWheelCollider.sidewaysFriction = rearRightFriction;

        CheckWheelDrift(rearLeftWheelCollider, rearLeftTrail, rearLeftSmoke, isDrifting);
        CheckWheelDrift(rearRightWheelCollider, rearRightTrail, rearRightSmoke, isDrifting);
    }

    private void CheckWheelDrift(WheelCollider wheel, TrailRenderer trail, ParticleSystem smoke, bool forceDrift) {
        WheelHit hit;
        bool wheelSliding = false;

        if (wheel.GetGroundHit(out hit)) {
            bool isSliding = Mathf.Abs(hit.sidewaysSlip) >= driftSlipThreshold;
            wheelSliding = isSliding || forceDrift;
        }

        if (trail != null) {
            trail.emitting = wheelSliding;
        }

        if (smoke != null) {
            if (wheelSliding && !smoke.isPlaying) {
                smoke.Play();
            } else if (!wheelSliding && smoke.isPlaying) {
                smoke.Stop();
            }
        }
    }

    private void AddDownforce() {
        float currentDownforce = isDrifting ? downforce * 0.3f : downforce;
        rb.AddForce(-transform.up * currentDownforce * rb.linearVelocity.magnitude);
    }

    private void UpdateWheels() {
        UpdateSingleWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        UpdateSingleWheel(frontRightWheelCollider, frontRightWheelTransform);
        UpdateSingleWheel(rearRightWheelCollider, rearRightWheelTransform);
        UpdateSingleWheel(rearLeftWheelCollider, rearLeftWheelTransform);
    }

    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform) {
        Vector3 pos;
        Quaternion rot; 
        wheelCollider.GetWorldPose(out pos, out rot);
        wheelTransform.rotation = rot;
        wheelTransform.position = pos;
    }

    private void EngineSound() {
        currentspeed = rb.linearVelocity.magnitude;
        float speedRatio = Mathf.Clamp01(currentspeed / maxSpeed);
        PitchFromCar = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        carAudio.pitch = PitchFromCar;
    }
}
