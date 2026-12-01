using UnityEngine;

public class MechanismTransparency : MonoBehaviour
{
    [Range(0f, 1f)]
    public float transparency = 0.5f;

    private Material instanceMaterial;

    void Start()
    {
        // Accessing .material creates a unique copy for this object only
        instanceMaterial = GetComponent<Renderer>().material;
        SetAlpha(transparency);
    }

    public void SetAlpha(float alpha)
    {
        // Works for URP (_BaseColor) and Built-in (_Color)
        Color color = instanceMaterial.color;
        color.a = alpha;
        instanceMaterial.color = color;
    }
}
