using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[System.Serializable]
public class WaypointNode
{
    public Transform point;
    public float waitTime = 3f; 
}

[System.Serializable]
public class PatrolPath
{
    public string pathName; 
    public WaypointNode[] waypoints; 
}

public class GuardAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public PatrolPath[] patrolPaths; 
    public float patrolSpeed = 2f;
    private int currentPathIndex = 0;     
    private int currentWaypointIndex = 0; 
    private bool isWaiting = false;

    [Header("Chase Settings")]
    public float chaseSpeed = 5.5f;      
    public float catchDistance = 1.5f;   

    [Header("Investigation & Alarm")]
    public float investigateSpeed = 3.5f;
    public float alarmRunSpeed = 6.5f; 
    public bool isAlarmActive = false; 

    [Header("States")]
    public bool AlertTrigger = false;    
    private bool isPlayerCaught = false; 
    public bool isInvestigating = false; // Khazane/Almari ke liye purani state
    
    // --- COIN COIN COIN VARIABLES (NEW) ---
    private bool isCheckingCoin = false; 
    
    // --- NAYA: ALARM CHECK VARIABLE ---
    private bool isCheckingAlarmTarget = false;

    // --- ADVANCED ANTI-STUCK SYSTEM VARIABLES ---
    private bool wasChasing = false; 
    public float stuckThreshold = 1.5f; 
    private float stuckTimer = 0f; 
    private float distanceCheckTimer = 0f;
    private Vector3 lastCheckedPosition;

    private NavMeshAgent agent;
    private Animator anim;
    private GuardFOV fov;                

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        fov = GetComponent<GuardFOV>();  
        agent.speed = patrolSpeed;

        lastCheckedPosition = transform.position; 
        
        if (patrolPaths.Length > 0)
        {
            currentPathIndex = Random.Range(0, patrolPaths.Length);
            currentWaypointIndex = 0; 
            SetAgentDestination();
        }
    }

    void Update()
    {
        if (isPlayerCaught) return;

        AlertTrigger = fov.canSeePlayer;
        anim.SetBool("AlertTrigger", AlertTrigger);
        anim.SetFloat("Guard_Speed", agent.velocity.magnitude);

        // --- 1. CHASE & LOST PLAYER LOGIC ---
        if (AlertTrigger)
        {
            isInvestigating = false;
            isCheckingCoin = false;
            isCheckingAlarmTarget = false; // Chase aagaya toh baqi sab cancel
            wasChasing = true; 
            ChasePlayer(); 
        }
        else 
        {
            if (wasChasing)
            {
                wasChasing = false;
                Debug.Log("Player ghaib ho gaya! Wapis duty par ja raha hu.");
                agent.ResetPath(); 
                SetAgentDestination(); 
            }

            if (isInvestigating)
            {
                Investigate();
            }
            else if (isCheckingCoin)
            {
                CheckCoinLogic();
            }
            // --- NAYA LOGIC: Agar Alarm bja hai toh pehle target check karega ---
            else if (isCheckingAlarmTarget) 
            {
                CheckAlarmDestinationLogic();
            }
            // Agar koi aur kaam nahi kar raha, toh Patrol karega (Chahay alarm on ho ya off)
            else 
            {
                Patrol(); 
            }
        }

        // --- 2. PROFESSIONAL ANTI-STUCK SYSTEM ---
        ApplyAntiStuckLogic();
    }

    public void TriggerAlarm(Vector3 treasureLocation)
    {
        if (isPlayerCaught) return;

        isAlarmActive = true;
        isInvestigating = false;
        isCheckingCoin = false; 
        isCheckingAlarmTarget = true; // Guard ko bolo khazana check kare
        
        StopAllCoroutines(); 
        StartCoroutine(AlarmPanicSequence(treasureLocation));
    }

    private IEnumerator AlarmPanicSequence(Vector3 targetPos)
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        
        anim.SetBool("isLooking", true);
        yield return new WaitForSeconds(3f);

        anim.SetBool("isLooking", false);
        agent.isStopped = false;
        agent.speed = alarmRunSpeed;
        agent.SetDestination(targetPos);
    }

    // --- NAYA FUNCTION: Alarm tak pohnchne ke baad ka logic ---
    void CheckAlarmDestinationLogic()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            isCheckingAlarmTarget = false;
            StartCoroutine(LookAroundAfterAlarm());
        }
    }

    private IEnumerator LookAroundAfterAlarm()
    {
        isWaiting = true;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        
        anim.SetBool("isLooking", true); 
        
        // Khazane ke paas 4 seconds ruk kar dekhega
        yield return new WaitForSeconds(4f); 

        anim.SetBool("isLooking", false); 
        agent.isStopped = false;
        isWaiting = false;

        Debug.Log("<color=orange>Khazana check kar liya! Wapas normal patrol par jaa raha hu (Lekin door khula rahega).</color>");
        
        // Dobara Patrol chalu!
        SetAgentDestination();
    }

    // ==========================================
    // PURANI LOGIC (ALMARI / KHAZANA) - UNTOUCHED
    // ==========================================
    public void HearSound(Vector3 soundLocation)
    {
        if (AlertTrigger || isPlayerCaught || isAlarmActive) return; 

        StopAllCoroutines(); 
        isWaiting = false;
        anim.SetBool("isLooking", false);
        isInvestigating = true;
        agent.isStopped = false;
        agent.speed = investigateSpeed;
        agent.SetDestination(soundLocation);
    }

    void Investigate()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            isInvestigating = false;
            StartCoroutine(WaitAndLookAround());
        }
    }


    // ==========================================
    // COIN COIN COIN INDEPENDENT SYSTEM - UNTOUCHED
    // ==========================================
    public void HearCoinSound(Vector3 soundLocation)
    {
        if (AlertTrigger || isPlayerCaught || isAlarmActive || isInvestigating) return; 

        StopAllCoroutines(); 
        isWaiting = false;
        anim.SetBool("isLooking", false);
        
        isCheckingCoin = true;
        agent.isStopped = false;
        
        agent.speed = chaseSpeed; 
        agent.SetDestination(soundLocation);
        Debug.Log("<color=cyan>Guard: Coin ki awaz aayi! Bhaag kar check karne ja raha hu.</color>");
    }

    void CheckCoinLogic()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            isCheckingCoin = false;
            StartCoroutine(LookAroundAtCoin()); 
        }
    }

    private IEnumerator LookAroundAtCoin()
    {
        isWaiting = true; 
        agent.isStopped = true;
        agent.velocity = Vector3.zero; 
        
        anim.SetBool("isLooking", true); 
        
        yield return new WaitForSeconds(3f); 

        anim.SetBool("isLooking", false); 
        agent.isStopped = false;
        isWaiting = false;

        SetAgentDestination();
    }


    // ==========================================
    // PATROL & CHASE LOGIC - UNTOUCHED
    // ==========================================
    void Patrol()
    {
        if (isWaiting) return;

        agent.speed = patrolSpeed;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            if (patrolPaths.Length == 0 || patrolPaths[currentPathIndex].waypoints.Length == 0) return;
            StartCoroutine(WaitAndLookAround());
        }
    }

    private IEnumerator WaitAndLookAround()
    {
        isWaiting = true;
        float waitDuration = patrolPaths[currentPathIndex].waypoints[currentWaypointIndex].waitTime;

        if (waitDuration > 0f)
        {
            agent.isStopped = true;
            anim.SetBool("isLooking", true); 
            
            yield return new WaitForSeconds(waitDuration);

            anim.SetBool("isLooking", false);
            agent.isStopped = false;
        }

        if (!AlertTrigger)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= patrolPaths[currentPathIndex].waypoints.Length)
            {
                int newPath;
                do
                {
                    newPath = Random.Range(0, patrolPaths.Length);
                } while (newPath == currentPathIndex && patrolPaths.Length > 1);

                currentPathIndex = newPath;
                currentWaypointIndex = 0; 
            }
            
            SetAgentDestination();
        }
        
        isWaiting = false;
    }

    void SetAgentDestination()
    {
        if (patrolPaths[currentPathIndex].waypoints[currentWaypointIndex].point != null)
        {
            agent.SetDestination(patrolPaths[currentPathIndex].waypoints[currentWaypointIndex].point.position);
        }
    }

    void ChasePlayer()
    {
        if (isWaiting)
        {
            StopAllCoroutines(); 
            isWaiting = false;
            anim.SetBool("isLooking", false);
        }

        // Agent ko player ki taraf bhejein
        agent.isStopped = false; 
        agent.speed = chaseSpeed;
        agent.SetDestination(fov.player.position);

        // ==========================================
        // THE ULTIMATE FIX: Y-Axis (Height) ko ignore karein
        // ==========================================
        Vector3 guardFlatPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 playerFlatPos = new Vector3(fov.player.position.x, 0f, fov.player.position.z);
        
        float exactDistance = Vector3.Distance(guardFlatPos, playerFlatPos);

        // Agar zameen par distance catchDistance ke barabar ya kam ho, toh FORAN pakro!
        if (exactDistance <= catchDistance)
        {
            CatchPlayer();
        }
    }

void CatchPlayer()
    {
        // 1. STATE LOCK (Boht zaroori hai, taake yeh code baar baar na chale)
        if (isPlayerCaught) return; 
        isPlayerCaught = true;
        
        Debug.Log("<color=red>BUSTED! INSTANT GAME OVER TRIGGERED!</color>"); 

        // === PHASE 1: NAVMESH AGENT KO COMPLETELY KILL KAREIN ===
        if (agent != null && agent.isActiveAndEnabled)
        {
            // Fauran rasta reset karein aur agent ko disable kar dein
            agent.ResetPath();
            agent.isStopped = true;
            agent.velocity = Vector3.zero; // Purani velocity ko fauran clean karein
            agent.updatePosition = false;  // Agent ki visual position update band karein
            agent.enabled = false;         // Component ko hi band kar dein
        }

        // === PHASE 2: ANIMATIONS AUR VELOCITY KO INSTANT ZERO KAREIN ===
        // Animations ko aik pose mein freeze kar do
        if (anim != null)
        {
            anim.SetBool("AlertTrigger", false); 
            anim.SetBool("isLooking", false);
            anim.SetFloat("Guard_Speed", 0f); 
            anim.speed = 0f; // Animations ki speed hi ruk do, wo statue ban jaye
        }

        // === PHASE 3: HAR KISM KA PHYSICAL OVERLAP CHHUPAYEIN ===
        // Isay use karein agar abhi bhi guard player ke collider se overlap kar raha hai.
        // Guard ka collider disable kar do taake physical push stop ho jaye
        CapsuleCollider guardCollider = GetComponent<CapsuleCollider>();
        if (guardCollider != null)
        {
            guardCollider.enabled = false;
        }

        // === PHASE 4: TIME FREEZE AUR UI (BACKEND KO INSTANT ROKO) ===
        // GameUIManager khud direct Time.timeScale = 0f; use karta hai, usay direct call karein
        if (GameUIManager.Instance != null)
        {
            // Is function ke call hone ke agli hi second game freeze ho jani chahiye
            GameUIManager.Instance.TriggerGameOver();
        }
    }

    // ==========================================
    // ANTI-STUCK ENGINE LOGIC - UNTOUCHED
    // ==========================================
    void ApplyAntiStuckLogic()
    {
        if (isWaiting || isPlayerCaught || agent.isStopped)
        {
            stuckTimer = 0f;
            distanceCheckTimer = 0f;
            return;
        }

        if (agent.hasPath && agent.remainingDistance > agent.stoppingDistance)
        {
            distanceCheckTimer += Time.deltaTime;

            if (distanceCheckTimer >= 0.5f)
            {
                float distanceMoved = Vector3.Distance(transform.position, lastCheckedPosition);

                if (distanceMoved < 0.1f)
                {
                    stuckTimer += distanceCheckTimer;

                    if (stuckTimer >= stuckThreshold)
                    {
                        ResolveStuckState();
                    }
                }
                else
                {
                    stuckTimer = 0f; 
                }

                lastCheckedPosition = transform.position;
                distanceCheckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
            distanceCheckTimer = 0f;
        }
    }
    
    void ResolveStuckState()
    {
        

        Vector3 currentTarget = agent.destination;
        agent.ResetPath();

        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 2.0f, NavMesh.AllAreas))
        {
            transform.position = hit.position; 
        }

        agent.SetDestination(currentTarget);
        stuckTimer = 0f;
    }
}