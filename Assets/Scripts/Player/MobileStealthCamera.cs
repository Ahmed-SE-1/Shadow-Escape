using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MobileStealthCamera : MonoBehaviour
{
     public Transform player; 
    [Header("Target & Positioning")]
// Y=8 to 10 (neeche), Z=-5 to -7 (thora paas)
public Vector3 offset = new Vector3(0f, 9f, -6f); 

[Header("Camera Feel")]
// 5 to 7 range is good for mobility
public float smoothSpeed = 6f; 

// X=55 to 65. If you lower Y, you need to lower angle too.
public float cameraAngleX = 60f;
    void Start()
    {
        // Automatically Player ko tag se dhoondna
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        // Camera ka top-down angle fix karna
        // transform.rotation = Quaternion.Euler(cameraAngleX, 0f, 0f);
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Player ki movemement smooth karne ke liye script ko thora complex kiya hai
        Vector3 targetPosition = player.position + offset;

        // Fixed rotation ensures that the camera always points perfectly down
        transform.rotation = Quaternion.Euler(cameraAngleX, 0f, 0f);

        // Smoothly us position taraf glide karo
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}