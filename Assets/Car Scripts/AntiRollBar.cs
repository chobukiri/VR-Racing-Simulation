using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AntiRollBar : MonoBehaviour
{
    public WheelCollider WheelL;
    public WheelCollider WheelR;
    public float antiRollForce = 70000.0f;

    private Rigidbody carRigidbody;

    void Start()
    {
        carRigidbody = GetComponent<Rigidbody>();
        if (carRigidbody == null)
        {
            Debug.LogError("Rigidbody not found!");
        }
    }

    void FixedUpdate()
    {
        ApplyAntiRoll(WheelL, WheelR);
    }

    void ApplyAntiRoll(WheelCollider left, WheelCollider right)
    {
        WheelHit hitL, hitR;
        float travelL = 1f, travelR = 1f;

        bool groundedL = left.GetGroundHit(out hitL);
        bool groundedR = right.GetGroundHit(out hitR);

        if (groundedL)
        {
            travelL = (-left.transform.InverseTransformPoint(hitL.point).y - left.radius) / left.suspensionDistance;
        }
        if (groundedR)
        {
            travelR = (-right.transform.InverseTransformPoint(hitR.point).y - right.radius) / right.suspensionDistance;
        }

        float antiRoll = (travelL - travelR) * antiRollForce;

        if (groundedL)
        {
            carRigidbody.AddForceAtPosition(left.transform.up * -antiRoll, left.transform.position);
        }
        if (groundedR)
        {
            carRigidbody.AddForceAtPosition(right.transform.up * antiRoll, right.transform.position);
        }
    }
}
