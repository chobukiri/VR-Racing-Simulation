using UnityEngine;
using System.Collections.Generic;

public class InputManager : MonoBehaviour
{
    public float throttle;
    public float steer;
    public bool l;
    public bool brake;
    public bool boost;

    void Update()
    {
        throttle = Input.GetAxis("Vertical");
        steer = Input.GetAxis("Horizontal");

        l = Input.GetKeyDown(KeyCode.L);

        brake = Input.GetKey(KeyCode.Space);

        boost = Input.GetKey(KeyCode.LeftShift);
    }
}
