using UnityEngine;

public class LightingAngle : MonoBehaviour
{
    // X = vertical sun height, Y = horizontal compass direction
    public Vector3 targetAngle = new Vector3(65f, -70f, -65f);

    private Light targetLight;
    public float emissionIntensity = 0.1f;

    void Start()
    {
        // Sets the exact rotation in world space
        transform.rotation = Quaternion.Euler(targetAngle);

        targetLight = GetComponent<Light>();
    }

    public void Evening()
    {
        targetAngle = new Vector3(25f, 65f, -65f);

        transform.rotation = Quaternion.Euler(targetAngle);

        targetLight.intensity = emissionIntensity;
    }
}

