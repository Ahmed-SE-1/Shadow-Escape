using UnityEngine;

public class AlmariSensor : MonoBehaviour
{
    [Header("References")]
    public GuardAI hallGuardScript; 
    public Transform playerTransform; 
    
 
    public Transform wardrobeDoor;    

    public Transform guardStandPoint; 

    [Header("Detection Settings")]
    public float detectionRadius = 3f; 
    public float autoCloseDelay = 3f; // 3 Seconds baad automatically band ho jayegi

    [Header("Door Rotation Settings")]
    public float openAngle = 90f;      // Darwaza kitne degree khulega
    public float rotationSpeed = 3f;   // Kitni aaram se khulega/band hoga
    
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isOpen = false;
    private bool wasOpen = false;
    
    [Header("Audio")]
    private AudioSource audioSource;
    public AudioClip creakSound;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        // Guard dhoondne ka tareeqa
        if (hallGuardScript == null)
        {
            GameObject g = GameObject.Find("Hall_Guard");
            if (g == null) g = GameObject.FindWithTag("Guard");
            if (g != null) hallGuardScript = g.GetComponent<GuardAI>();
        }

        // Player dhoondne ka tareeqa
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        // Agar alag se door child object nahi diya, toh poori almari ghumegi
        if (wardrobeDoor == null)
        {
            wardrobeDoor = this.transform;
        }

        // Original aur Open rotations save karo
        closedRotation = wardrobeDoor.rotation;
        openRotation = Quaternion.Euler(wardrobeDoor.eulerAngles + new Vector3(0, openAngle, 0));
    }

    void Update()
    {
        bool shouldBeOpen = false;

        // Condition 1: Alarm check (Alarm me hamesha khuli rahegi)
        if (hallGuardScript != null && hallGuardScript.isAlarmActive)
        {
            shouldBeOpen = true;
        }
        // Condition 2: Guard Chase check (SIRF tab khulegi jab guard CHASE kar raha ho [AlertTrigger] aur 10m ke andar ho)
        else if (hallGuardScript != null && hallGuardScript.AlertTrigger)
        {
            float distToGuard = Vector3.Distance(transform.position, hallGuardScript.transform.position);
            if (distToGuard < 10f) 
            {
                shouldBeOpen = true;
            }
        }
        // Condition 3: Player approach (Normal distance check)
        else if (playerTransform != null)
        {
            float distToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            if (distToPlayer < detectionRadius)
            {
                shouldBeOpen = true;
            }
        }

        // --- OPEN / CLOSE MANAGER ---
        if (shouldBeOpen)
        {
            isOpen = true;
            CancelInvoke("CloseAlmari"); // Agar band hone ka timer chal raha tha toh cancel karo
        }
        else
        {
            // Agar pehle khuli thi aur ab koi paas nahi hai, toh 3 sec ka timer start karo
            // Lekin check karo ke alarm active na ho
            if (isOpen && (hallGuardScript == null || !hallGuardScript.isAlarmActive))
            {
                if (!IsInvoking("CloseAlmari"))
                {
                    Invoke("CloseAlmari", autoCloseDelay);
                }
            }
        }

        // --- SMOOTH ROTATION (Ab ye Darwaza Kholega bhi aur Band bhi karega!) ---
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        wardrobeDoor.rotation = Quaternion.Lerp(wardrobeDoor.rotation, targetRotation, Time.deltaTime * rotationSpeed);

        // --- SOUND LOGIC ---
        if (isOpen && !wasOpen)
        {
            PlaySoundAndAlertGuard();
        }
        wasOpen = isOpen;
    }

    void CloseAlmari()
    {
        isOpen = false;
     
    }

    void PlaySoundAndAlertGuard()
    {
        if (creakSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(creakSound);
        }

        // Sound alert sirf tab jaye jab guard pehle se chase NA kar raha ho (taake rasta bhatak na jaye)
        if (hallGuardScript != null && guardStandPoint != null && !hallGuardScript.AlertTrigger)
        {
            hallGuardScript.HearSound(guardStandPoint.position);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}