using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(LightingManager))]
public class CarControllerVR : MonoBehaviour
{
    [Header("Input")]
    public InputActionAsset inputActions;

    [Header("Wheel Setup")]
    public List<WheelCollider> throttleWheels;
    public List<GameObject> steeringWheels;
    public List<GameObject> meshes;

    [Header("Physics")]
    public float strengthCoefficient = 1500f;
    public float maxTurn = 20f;
    public float brakeStrength = 1500f;
    public float downforce = 400f;
    public float maxSpeed = 40f;

    [Header("Misc")]
    public Transform CenterMass;
    public List<GameObject> tailLights;

    [Header("Reset Settings")]
    public float resetHeight = 2.5f;
    public float flipThreshold = 0.5f;

    private Rigidbody rb;
    private LightingManager lm;

    // Input Actions
    private InputAction throttleInput;
    private InputAction steerInput;
    private InputAction brakeInput;
    private InputAction boostInput;
    private InputAction reverseInput;
    private InputAction lightToggleInput;
    private InputAction resetCarInput;

    private bool lightsOn = false;

    [Header("Audio")]
    public AudioSource engineIdleAudioSource;  
    public AudioSource engineAccelAudioSource; 
    public AudioClip engineIdleClip;
    public AudioClip engineAccelClip;
    public float minPitch = 1.0f;
    public float maxPitch = 2.5f;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        lm = GetComponent<LightingManager>();

        if (CenterMass)
            rb.centerOfMass = CenterMass.position;

        rb.mass = 1500f;
        rb.drag = 0.1f;
        rb.angularDrag = 0.05f;

        // Input bindings
        var rightHand = inputActions.FindActionMap("XRI RightHand");
        var leftHand = inputActions.FindActionMap("XRI LeftHand");

        throttleInput = rightHand.FindAction("Trigger");
        brakeInput = rightHand.FindAction("Grip Press");
        boostInput = rightHand.FindAction("PrimaryButton");       // A 
        reverseInput = rightHand.FindAction("SecondaryButton");     // B 
        resetCarInput = rightHand.FindAction("Thumbstick Click");    // Joystick click
        lightToggleInput = leftHand.FindAction("SecondaryButton");      // X 
        steerInput = leftHand.FindAction("Thumbstick Horizontal");

        inputActions.Enable();

        if (engineIdleAudioSource != null && engineIdleClip != null)
        {
            engineIdleAudioSource.clip = engineIdleClip;
            engineIdleAudioSource.loop = true;
            engineIdleAudioSource.playOnAwake = false;
            engineIdleAudioSource.spatialBlend = 1f; 
            engineIdleAudioSource.Play();
        }

        if (engineAccelAudioSource != null && engineAccelClip != null)
        {
            engineAccelAudioSource.clip = engineAccelClip;
            engineAccelAudioSource.loop = true;
            engineAccelAudioSource.playOnAwake = false;
            engineAccelAudioSource.spatialBlend = 1f; 
            engineAccelAudioSource.Play();
        }

    }

    void Update()
    {
        if (lightToggleInput.triggered && !lightsOn)
        {
            lm.ToggleHeadLights();
            lightsOn = true;
        }
        else if (!lightToggleInput.IsPressed())
        {
            lightsOn = false;
        }

        bool braking = brakeInput.IsPressed();
        foreach (GameObject tl in tailLights)
        {
            Renderer rend = tl.GetComponent<Renderer>();
            if (rend != null)
            {
                Material mat = rend.material;
                mat.SetColor("_EmissionColor", braking ? Color.red : Color.black);
            }
        }

        if (resetCarInput.triggered && IsFlipped())
        {
            ResetCar();
        }

        if (engineAccelAudioSource != null)
        {
            float throttle = throttleInput.ReadValue<float>();
            float speedPercent = rb.velocity.magnitude / maxSpeed;

            float targetPitch = Mathf.Lerp(minPitch, maxPitch, speedPercent);
            float targetVolume = Mathf.Clamp(throttle, 0.1f, 1f);

            engineAccelAudioSource.pitch = Mathf.Lerp(engineAccelAudioSource.pitch, targetPitch, Time.deltaTime * 5f);
            engineAccelAudioSource.volume = Mathf.Lerp(engineAccelAudioSource.volume, targetVolume, Time.deltaTime * 5f);
        }

    }


    void FixedUpdate()
    {
        float throttle = throttleInput.ReadValue<float>(); // 0–1
        float steer = steerInput.ReadValue<float>();    // -1 to 1
        bool braking = brakeInput.IsPressed();
        bool boosting = boostInput.IsPressed();
        bool reversing = reverseInput.IsPressed();

        float direction = reversing ? -1f : 1f;
        float currentStrength = (boosting ? strengthCoefficient * 5f : strengthCoefficient) * direction;

        // Apply downforce
        rb.AddForce(-transform.up * downforce * rb.velocity.magnitude);

        // Clamp max speed
        if (rb.velocity.magnitude > maxSpeed)
            rb.velocity = rb.velocity.normalized * maxSpeed;

        // Apply motor/brake
        foreach (WheelCollider wheel in throttleWheels)
        {
            if (braking)
            {
                wheel.motorTorque = 0f;
                wheel.brakeTorque = brakeStrength;
            }
            else
            {
                wheel.motorTorque = currentStrength * throttle;
                wheel.brakeTorque = 0f;
            }
        }

        // Steering
        foreach (GameObject wheel in steeringWheels)
        {
            WheelCollider wc = wheel.GetComponent<WheelCollider>();
            float targetAngle = maxTurn * steer;
            wc.steerAngle = Mathf.Lerp(wc.steerAngle, targetAngle, Time.deltaTime * 5f);

            // Visual rotation
            Vector3 localEuler = wheel.transform.localEulerAngles;
            localEuler.y = steer * maxTurn;
            wheel.transform.localEulerAngles = localEuler;
        }

        // Wheel mesh sync
        for (int i = 0; i < throttleWheels.Count && i < meshes.Count; i++)
        {
            Vector3 pos;
            Quaternion rot;
            throttleWheels[i].GetWorldPose(out pos, out rot);
            meshes[i].transform.position = pos;
            meshes[i].transform.rotation = rot;
        }
    }

    private bool IsFlipped()
    {
        return Vector3.Dot(transform.up, Vector3.up) < flipThreshold;
    }

    private void ResetCar()
    {
        Vector3 newPos = transform.position + Vector3.up * resetHeight;
        transform.position = newPos;
        transform.rotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Debug.Log("Car has been reset.");
    }
}
