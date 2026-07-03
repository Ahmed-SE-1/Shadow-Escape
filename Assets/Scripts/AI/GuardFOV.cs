using System.Collections;
using UnityEngine;
using UnityEngine.AI; // NavMesh Agent control karne ke liye zaroori hai

public class GuardFOV : MonoBehaviour
{
    // --- Existing Enums & States ---
    public enum GuardState { Patrol, Investigate, Chase }
    [Header("AI State")]
    public GuardState currentState = GuardState.Patrol;

    [Header("Vision Settings")]
    public float viewRadius = 10f;         // Khare hue player ko dekhne ki range (Normal Range)
    public float crouchViewRadius = 5f;    // Crouch kiye hue player ko dekhne ki range (Reduced Range)
    [Range(0, 360)]
    public float viewAngle = 90f;          // Guard ka Field of View angle

    [Header("Stealth & Cover Settings")]
    public float standingTargetHeight = 1.0f;  // Khare player ki chest height
    public float crouchingTargetHeight = 0.4f; // Jhuke hue player ki height (Table/Boxes ke peeche chupne ke liye)
    
    [Header("Detection Layers")]
    public LayerMask targetMask;   // PlayerLayer yahan assign karein
    public LayerMask obstacleMask; // ObstacleLayer (Deewar, table, boxes) yahan assign karein

    [Header("Status")]
    public bool canSeePlayer;
    public Transform player;

    [Header("AI Search Timer Settings")]
    public float maxSearchTime = 5f;       // Player na milne par guard kitni der dhoondhega
    private float searchTimer = 0f;

    // --- References ---
    private PlayerMovement playerScript;
    private NavMeshAgent agent;

    void Start()
    {
        // NavMesh Agent ka reference get karein
        agent = GetComponent<NavMeshAgent>();

        // Agar player assign nahi kiya, toh automatically dhoond lo
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        // Player script ka component get kar lo
        if (player != null)
        {
            playerScript = player.GetComponent<PlayerMovement>();
        }

        // Vision check loop start karo
        StartCoroutine(FOVRoutine());
    }

    void Update()
    {
        // --- Professional Stuck Prevention / Search Timer Logic ---
        if (currentState == GuardState.Investigate)
        {
            // Agar guard secret room ya uski aakhri check-point location par pahuche ya rasta block ho
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                searchTimer += Time.deltaTime;

                // 5 seconds guzar gaye aur player nahi mila, toh haar maan lo
                if (searchTimer >= maxSearchTime)
                {
                    ReturnToPatrol();
                }
            }
        }
    }

    private IEnumerator FOVRoutine()
    {
        float delay = 0.2f; // Har 0.2 second baad check karega (Performance friendly)
        WaitForSeconds wait = new WaitForSeconds(delay);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
        // Agar player ya player script nahi mili toh check aage na barhao
        if (player == null || playerScript == null) return;

        // 1. Player Movement script se direct check karo ke kya player crouch kar raha hai?
        bool isPlayerCrouching = playerScript.isCrouching;

        // 2. Dynamic Radius: Player ki state ke hisaab se dekhne ki range set karo
        float currentRadius = isPlayerCrouching ? crouchViewRadius : viewRadius;

        // Radius ke andar check karo
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, currentRadius, targetMask);

        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 directionToTarget = (target.position - transform.position).normalized;

            // 3. Angle Check: Kya player guard ke aage wale angle mein hai?
            if (Vector3.Angle(transform.forward, directionToTarget) < viewAngle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                // 4. Dynamic Target Height (Low Cover Logic)
                float currentHeightOffset = isPlayerCrouching ? crouchingTargetHeight : standingTargetHeight;
                
                // Raycast guard ki aankhon (1.5f) se player ke target offset tak jayegi
                Vector3 rayOrigin = transform.position + Vector3.up * 1.5f; 
                Vector3 targetPos = target.position + Vector3.up * currentHeightOffset; 

                // Raycast Line of Sight Check: Kya beech mein deewar ya chota cover hai?
                if (!Physics.Raycast(rayOrigin, (targetPos - rayOrigin).normalized, distanceToTarget, obstacleMask))
                {
                    canSeePlayer = true;
                    currentState = GuardState.Chase; // Player dekh liya! Chase state mein jao
                    searchTimer = 0f; // Timer reset karein kyunke player samne hai
                    
                    // Yahan aap player ko chase karne ka destination de sakte hain:
                    if(agent != null) agent.SetDestination(player.position);
                }
                else
                {
                    OnPlayerLost();
                }
            }
            else
            {
                OnPlayerLost();
            }
        }
        else if (canSeePlayer)
        {
            OnPlayerLost();
        }
    }

    private void OnPlayerLost()
    {
        canSeePlayer = false;

        // Agar guard pehle chase kar raha tha aur ab player nazar nahi aa raha, toh investigate state mein jao
        if (currentState == GuardState.Chase)
        {
            currentState = GuardState.Investigate;
            searchTimer = 0f; // Naya timer shuru karein
        }
    }

    private void ReturnToPatrol()
{
    searchTimer = 0f;
    currentState = GuardState.Patrol;
    
    Debug.Log("<color=yellow>Player ghaib ho gaya! Wapis duty par ja raha hu.</color>");
    
    // --- UPDATE: Apni main GuardAI script ko batao ke rasta reset kare ---
    GuardAI mainAI = GetComponent<GuardAI>();
    if (mainAI != null)
    {
        mainAI.isInvestigating = false; // Purani investigation khatam
        // GuardAI ka Update loop khud hi isay wapas Patrol() par bhej dega!
    }
}
}