using UnityEngine;
using System.Collections;

public class LightControl : MonoBehaviour
{
    Light FlashLight;
    public bool lightOn = false;
    public int spotAngle = 30;
    public int range = 30;
    public float intensity = 1f;

    void Awake()
    {
        FlashLight = GetComponent<Light>();
        if (!lightOn)
            FlashLight.enabled = false;
        else
            FlashLight.enabled = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!lightOn)
            {
                FlashLight.enabled = true;
                lightOn = true;
            }
            else
            {
                FlashLight.enabled = false;
                lightOn = false;
            }
        }

        if(Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            if (range < 50)
            {
                spotAngle -= 5;
                range += 5;
                intensity += 0.2f;
                FlashLight.intensity = intensity;
                FlashLight.spotAngle = spotAngle;
                FlashLight.range = range;
            }
        }

        if(Input.GetKeyDown(KeyCode.KeypadMinus))
        {
            if (range > 10)
            {
                spotAngle += 5;
                range -= 5;
                intensity -= 0.2f;
                FlashLight.intensity = intensity;
                FlashLight.spotAngle = spotAngle;
                FlashLight.range = range;
            }
        }
    }
}