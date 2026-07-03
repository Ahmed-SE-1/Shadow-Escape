using UnityEngine;

public class AutoDoor : MonoBehaviour
{
    public Transform MyDoor;
    public float openAngle = 90f;
    public float smoothSpeed = 3f;
    private bool isOpen = false;
    private Quaternion defaultRotation;
    private Quaternion openRotation;
    
    [Header("Door Settings")]
    [Tooltip("Agar ye secret door hai, toh check lagao, baaki normal doors par uncheck rakhein")]
    public bool isSecretDoor = false; 
    public float autoCloseDelay = 3f; // Almari ki tarah strict 3 seconds ka delay

    [Header("Detection Targets")]
    public Transform playerTransform;
    public Transform guardTransform; 
    public float detectionRadius = 8f;

    private Collider doorCollider;
    private float currentAngle = 0f;
    public float triggerThreshold = 45f;

    // References for dynamic connection
    private PlayerInventory playerInventory; 
    private GuardAI guardScript; 

    // --- NAYA VARIABLE: SPAM SE BACHNE KE LIYE ---
    private bool hasShownAlert = false; 

    void Start()
    {
        if (MyDoor == null)
        {
            MyDoor = this.transform;
        }

        if (MyDoor != null)
        {
            defaultRotation = MyDoor.rotation;
            openRotation = Quaternion.Euler(
                MyDoor.eulerAngles.x,
                MyDoor.eulerAngles.y + openAngle,
                MyDoor.eulerAngles.z
            );

            doorCollider = MyDoor.GetComponent<Collider>();
            
            if (doorCollider != null)
                doorCollider.isTrigger = false;
        }

        if (playerTransform == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        if (playerTransform != null)
        {
            playerInventory = playerTransform.GetComponent<PlayerInventory>();
        }

        if (guardTransform == null)
        {
            GameObject g = GameObject.Find("Hall_Guard"); 
            if (g == null) g = GameObject.FindWithTag("Guard"); 
            if (g != null) guardTransform = g.transform;
        }

        if (guardTransform != null)
        {
            guardScript = guardTransform.GetComponent<GuardAI>();
        }
    }

    void Update()
    {
        bool shouldBeOpen = false;

        // ==========================================
        // 1. ALARM OVERRIDE LOGIC
        // ==========================================
        bool isAlarmActiveNow = (guardScript != null && guardScript.isAlarmActive);

        if (isSecretDoor && isAlarmActiveNow)
        {
            shouldBeOpen = true;
        }
        else
        {
            // ==========================================
            // 2. NORMAL DISTANCE LOGIC (Agar Alarm nahi hai)
            // ==========================================
            
            // --- PLAYER LOGIC ---
            if (playerTransform != null)
            {
                float playerDist = Vector3.Distance(transform.position, playerTransform.position);
                if (playerDist < detectionRadius)
                {
                    if (!isSecretDoor)
                    {
                        shouldBeOpen = true;
                    }
                    else if (isSecretDoor && playerInventory != null)
                    {
                        if (playerInventory.hasSecretKey)
                        {
                            shouldBeOpen = true; 
                        }
                        else
                        {
                            // --- SMART ONE-TIME ALERT LOGIC ---
                            // Agar abhi tak alert nahi dikhaya, toh sirf EK baar dikhao
                            if (!hasShownAlert)
                            {
                                if (GameUIManager.Instance != null)
                                {
                                    GameUIManager.Instance.ShowAlert("Secret Room! Find the key first.", 2f);
                                }
                                else
                                {
                                    Debug.LogWarning("GameUIManager scene mein nahi hai!");
                                }
                                hasShownAlert = true; // Lock laga diya taake baar baar na chale
                            }
                        }
                    }
                }
                else
                {
                    // Agar player range se BAHAR nikal gaya hai, toh lock khol do 
                    // taake jab wo agli dafa wapas aaye toh alert dobara aa sake
                    if (hasShownAlert)
                    {
                        hasShownAlert = false;
                    }
                }
            }

            // --- GUARD LOGIC ---
            if (guardTransform != null)
            {
                float guardDist = Vector3.Distance(transform.position, guardTransform.position);
                if (guardDist < detectionRadius)
                {
                    if (!isSecretDoor)
                    {
                        shouldBeOpen = true;
                    }
                }
            }
        }

        // --- OPEN / CLOSE MANAGER ---
        if (shouldBeOpen)
        {
            isOpen = true;
            CancelInvoke("CloseDoor"); 
        }
        else
        {
            if (isOpen)
            {
                if (!IsInvoking("CloseDoor"))
                {
                    Invoke("CloseDoor", autoCloseDelay);
                }
            }
        }

        // --- SMOOTH ROTATION ANIMATION & TRIGGER SYSTEM ---
        if (MyDoor != null)
        {
            Quaternion targetRotation = isOpen ? openRotation : defaultRotation;
            MyDoor.rotation = Quaternion.Slerp(MyDoor.rotation, targetRotation, Time.deltaTime * smoothSpeed);

            currentAngle = Quaternion.Angle(MyDoor.rotation, defaultRotation);

            if (doorCollider != null)
            {
                if (currentAngle > triggerThreshold)
                    doorCollider.isTrigger = true;  
                else
                    doorCollider.isTrigger = false; 
            }
        }
    }

    void CloseDoor()
    {
        isOpen = false;
        Debug.Log("<color=cyan><b>[Door Log]:</b></color> Door smoothly band ho gaya.");
    }
}