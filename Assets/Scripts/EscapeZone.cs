using UnityEngine;

public class EscapeZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check karein ke jo object trigger mein aaya hai wo Player hai?
        if (other.CompareTag("Player"))
        {
            // Check karein ke kya player ne khazana chori kar liya hai?
            if (GameUIManager.Instance != null)
            {
                if (GameUIManager.Instance.isTreasureStolen == true)
                {
                    // Player ke paas khazana hai! LEVEL COMPLETE!
                    Debug.Log("<color=green>MISSION ACCOMPLISHED! YOU WIN!</color>");
                    GameUIManager.Instance.TriggerGameWin();
                }
                
            }
        }
    }
}