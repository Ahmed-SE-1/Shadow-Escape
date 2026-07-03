using UnityEngine;

public class TreasureSpin : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float spinSpeed = 30f; // Khazane ki speed thodi slow aur VIP honi chahiye

    void Update()
    {
        // Khazane ko Y-Axis (Upar ki taraf) par smoothly ghumana
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
    }
}