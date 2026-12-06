using UnityEngine;
using System.Collections.Generic;

public class LightingManager : MonoBehaviour
{
    public List<Light> lights;
    private bool lightsOn = false; // track current state

    public virtual void ToggleHeadLights()
    {
        lightsOn = !lightsOn;

        foreach (Light light in lights)
        {
            light.intensity = lightsOn ? 1f : 0f;
        }

        Debug.Log("Headlights turned " + (lightsOn ? "ON" : "OFF"));
    }

}

