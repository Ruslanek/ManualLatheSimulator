using UnityEngine;

public class SpindleController : MonoBehaviour
{
    public float rpm = 200f;
    public bool isOn = true;

    void Update()
    {
        if (!isOn) return;

        float degPerSec = rpm * 6f; // 360 * rpm / 60
        transform.Rotate(0f, 0f, -degPerSec * Time.deltaTime);
    }
}