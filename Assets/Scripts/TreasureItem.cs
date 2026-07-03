using UnityEngine;

public class TreasureItem : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource alarmSource; // Inspector mein AlarmSystem wala object yahan drag karo

    private bool isStolen = false;

    void OnTriggerEnter(Collider other)
    {
        // Check agar player ne khazana touch kiya aur pehle chori nahi hua
        if (other.CompareTag("Player") && !isStolen)
        {
            StealTreasure();
        }
    }

    void StealTreasure()
    {
        isStolen = true;

        // 1. Alarm Bajao!
        if (alarmSource != null)
        {
            alarmSource.Play();
        }

        // 2. Guard ko signal bhejo (GuardAI se connection)
        GuardAI hallGuard = GameObject.Find("Hall_Guard").GetComponent<GuardAI>();
        if (hallGuard != null)
        {
            // Guard ko batayenge ke "Chori ho gayi hai, is location par aao!"
            hallGuard.TriggerAlarm(transform.position);
        }

        // ==========================================
        // THE WIN SYSTEM LINK: GameUIManager ko inform karein
        // ==========================================
        if (GameUIManager.Instance != null)
        {
            GameUIManager.Instance.isTreasureStolen = true; // Yeh line EscapeZone ko Win show karne degi!
            GameUIManager.Instance.ShowAlert("Treasure Stolen!");
        }
        
        // Hum sirf mesh renderer off kar dete hain taake script chalti rahe
        if (GetComponent<MeshRenderer>() != null)
        {
            GetComponent<MeshRenderer>().enabled = false; 
        }
    }
}