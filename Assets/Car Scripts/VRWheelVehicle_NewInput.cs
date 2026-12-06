using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class VRWheelVehicle_NewInput : MonoBehaviour
{
    [Header("Vehicle Settings")]
    public float maxSteerAngle = 30f;
    public float maxMotorForce = 800f;
    public float brakeForce = 1500f;
    public float reverseForceMultiplier = 0.6f; // less torque for reverse
    public float reverseDelay = 1.0f; // how long to hold brake before reverse

    [Header("Invert Controls (optional)")]
    public bool invertSteer = false;

    [Header("Wheel Colliders")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    private Rigidbody rb;
    private DrivingControls controls;

    private float steerValue;
    private float throttleValue;
    private float brakeValue;
    private bool reversing = false;
    private float brakeHoldTime = 0f;

    void Awake()
    {
        // Create the input actions object
        if (controls == null)
            controls = new DrivingControls();

        // --- Steering ---
        controls.CarControls.Steer.performed += ctx => steerValue = ctx.ReadValue<float>();
        controls.CarControls.Steer.canceled += ctx => steerValue = 0f;

        // --- Throttle ---
        controls.CarControls.Throttle.performed += ctx => throttleValue = ctx.ReadValue<float>();
        controls.CarControls.Throttle.canceled += ctx => throttleValue = 0f;

        // --- Brake ---
        controls.CarControls.Brake.performed += ctx => brakeValue = ctx.ReadValue<float>();
        controls.CarControls.Brake.canceled += ctx => brakeValue = 0f;
    }

    void OnEnable()
    {
        // Ensure controls exist before enabling
        if (controls == null)
            controls = new DrivingControls();

        controls.CarControls.Enable();
    }

    void OnDisable()
    {
        if (controls != null)
            controls.CarControls.Disable();
    }


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
    }

    float NormalizePedal(float value)
    {
        // Converts 1 (unpressed) → -1 (pressed) into 0 → 1
        return Mathf.InverseLerp(1f, -1f, value);
    }

    void FixedUpdate()
    {
        float steer = invertSteer ? -steerValue : steerValue;
        float throttle = NormalizePedal(throttleValue);
        float brake = NormalizePedal(brakeValue);

        // --- Apply steering ---
        float steerAngle = steer * maxSteerAngle;
        frontLeftCollider.steerAngle = steerAngle;
        frontRightCollider.steerAngle = steerAngle;

        // --- Reverse gear logic ---
        float speed = rb.velocity.magnitude;

        if (speed < 0.5f && brake > 0.1f && throttle < 0.1f)
        {
            brakeHoldTime += Time.fixedDeltaTime;

            if (brakeHoldTime > reverseDelay)
                reversing = true;
        }
        else if (throttle > 0.1f)
        {
            reversing = false;
            brakeHoldTime = 0f;
        }
        else if (brake < 0.1f)
        {
            brakeHoldTime = 0f;
        }

        // --- Calculate forces ---
        float motorTorque = 0f;
        float brakeTorque = 0f;

        if (reversing)
        {
            // Drive backwards when in reverse
            motorTorque = -brake * maxMotorForce * reverseForceMultiplier;
            brakeTorque = 0f;
        }
        else
        {
            motorTorque = throttle * maxMotorForce;
            brakeTorque = brake * brakeForce;
        }

        // --- Apply torques ---
        ApplyTorques(motorTorque, brakeTorque);

        // --- Debug info ---
        Debug.Log($"Throttle: {throttle:F2} | Brake: {brake:F2} | Reverse: {reversing} | Speed: {speed:F2}");
    }

    void ApplyTorques(float motorTorque, float brakeTorque)
    {
        // Apply to all four wheels (adjust as you like)
        frontLeftCollider.motorTorque = motorTorque;
        frontRightCollider.motorTorque = motorTorque;
        rearLeftCollider.motorTorque = motorTorque;
        rearRightCollider.motorTorque = motorTorque;

        frontLeftCollider.brakeTorque = brakeTorque;
        frontRightCollider.brakeTorque = brakeTorque;
        rearLeftCollider.brakeTorque = brakeTorque;
        rearRightCollider.brakeTorque = brakeTorque;
    }
}
