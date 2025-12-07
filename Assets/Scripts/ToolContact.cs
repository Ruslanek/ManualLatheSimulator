using UnityEngine;

public class ToolContact : MonoBehaviour
{
    public SimpleWorkpiece workpiece;
    public float depthPerHit = 0.02f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("OnTriggerEnter2D: " + other.name);

        if (other.GetComponent<SimpleWorkpiece>() != null)
        {
            Debug.Log("Съём материала!");
            workpiece.RemoveMaterial(depthPerHit);
        }
    }
}