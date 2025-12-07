using UnityEngine;

public class SimpleWorkpiece : MonoBehaviour
{
    [Header("Минимальный размер по толщине (Y)")]
    public float minThickness = 0.1f;

    public void RemoveMaterial(float amount)
    {
        var scale = transform.localScale;
        scale.y = Mathf.Max(minThickness, scale.y - amount);
        transform.localScale = scale;
    }
}