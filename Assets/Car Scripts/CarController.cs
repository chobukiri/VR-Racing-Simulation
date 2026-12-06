using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(InputManager))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(LightingManager))]
public class CarController : MonoBehaviour
{
    public InputManager im;
    public LightingManager lm;

    public List<WheelCollider> throttleWheels;
    public List<GameObject> steeringWheels;
    public List<GameObject> meshes;

    public float strengthCoefficient = 1500f;
    public float maxTurn = 20f;
    public float brakeStrength = 3000f;
    public float downforce = 400f;
    public float maxSpeed = 40f;

    public Transform CenterMass;
    public List<GameObject> tailLights;

    private Rigidbody rb;
    private bool lightsOn = false;

    void Start()
    {
        im = GetComponent<InputManager>();
        lm = GetComponent<LightingManager>();
        rb = GetComponent<Rigidbody>();

        if (CenterMass)
        {
            rb.centerOfMass = CenterMass.position;
        }

        rb.mass = 1500f;
        rb.drag = 0.1f;         
        rb.angularDrag = 0.05f; 
    }

    void Update()
    {
  
        if (im.l && !lightsOn)
        {
            lm.ToggleHeadLights();
            lightsOn = true;
        }
        else if (!im.l)
        {
            lightsOn = false;
        }

        foreach (GameObject tl in tailLights)
        {
            Renderer rend = tl.GetComponent<Renderer>();
            if (rend != null)
            {
                Material mat = rend.material;
                if (im.brake)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", Color.red);
                }
                else
                {
                    mat.SetColor("_EmissionColor", Color.black);
                }
            }
        }
    }

    void FixedUpdate()
    {
        // Apply downforce based on speed
        rb.AddForce(-transform.up * downforce * rb.velocity.magnitude);

        // max speed
        if (rb.velocity.magnitude > maxSpeed)
        {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }

        // Boos
        float currentStrength = im.boost ? strengthCoefficient * 5f : strengthCoefficient;

        // Motor and brake force
        foreach (WheelCollider wheel in throttleWheels)
        {
            if (im.brake)
            {
                wheel.motorTorque = 0f;
                wheel.brakeTorque = brakeStrength;
            }
            else
            {
                wheel.motorTorque = currentStrength * im.throttle;
                wheel.brakeTorque = 0f;
            }
        }

        foreach (GameObject wheel in steeringWheels)
        {
            WheelCollider wc = wheel.GetComponent<WheelCollider>();
            float targetAngle = maxTurn * im.steer;
            wc.steerAngle = Mathf.Lerp(wc.steerAngle, targetAngle, Time.deltaTime * 5f);

          
            Vector3 localEuler = wheel.transform.localEulerAngles;
            localEuler.y = im.steer * maxTurn;
            wheel.transform.localEulerAngles = localEuler;
        }

        for (int i = 0; i < throttleWheels.Count && i < meshes.Count; i++)
        {
            Vector3 pos;
            Quaternion rot;
            throttleWheels[i].GetWorldPose(out pos, out rot);
            meshes[i].transform.position = pos;
            meshes[i].transform.rotation = rot;
        }
    }
}
