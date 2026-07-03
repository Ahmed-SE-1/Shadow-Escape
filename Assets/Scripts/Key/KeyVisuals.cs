using UnityEngine;

public class KeyVisuals : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 90f;        // Chabi ki ghoomne ki raftaar
    public Vector3 rotationAxis = Vector3.up; // Kis direction mein ghumana hai (Default: Local Up)
    
    [Header("Professional Tilt")]
    [Range(0f, 45f)] 
    public float tiltAngle = 20f;             // AAA games wala tircha angle (Is se look professional aati hai)

    [Header("Floating Settings")]
    public float floatSpeed = 2f;             // Floating ko thoda slow aur smooth kiya hai
    public float floatHeight = 0.12f;         // Halka sa upar neeche ka jhatka

    private Vector3 startPosition;

    void Start()
    {
        // 1. Original position save karo
        startPosition = transform.position;

        // 2. Chabi ko start par hi ek professional tilted angle par set kar do
        // Is se chabi thodi tedi ho kar ghoomegi jo bohot premium lagta hai
        transform.localRotation = Quaternion.Euler(tiltAngle, 0f, 15f);
    }

    void Update()
    {
        // 1. PROFESSIONAL ROTATION: Space.World ki jagah Space.Self use kiya hai
        // Ab chabi apne hi tilted axis par ghoomegi, bina kisi jhatke ya wobble ke!
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime, Space.Self);

        // 2. SMOOTH FLOATING: Sin wave se position update
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}