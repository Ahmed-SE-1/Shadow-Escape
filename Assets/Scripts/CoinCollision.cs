using UnityEngine;

public class CoinCollision : MonoBehaviour
{
    [Header("Sound Settings")]
    public float soundRadius = 15f;    
    public LayerMask guardLayer;       
    public AudioClip coinSound;        
    
    private AudioSource audioSource;
    private bool hasHitGround = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        Destroy(gameObject, 5f); 
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHitGround) return; 

        hasHitGround = true;

        if (audioSource != null && coinSound != null)
        {
            audioSource.PlayOneShot(coinSound);
        }

  

        // Invisible ghera banao
        Collider[] colliders = Physics.OverlapSphere(transform.position, soundRadius, guardLayer);

  

        foreach (Collider col in colliders)
        {
            GuardAI guard = col.GetComponentInParent<GuardAI>();
            
            if (guard != null)
            {
               
                guard.HearCoinSound(transform.position);
            }
            else
            {
                // --- DEBUG LOG 4: Agar collider mila par script nahi mili ---
                Debug.Log("<color=red><b>[Coin Debug]:</b> Object mila par us par ya uske parent par 'GuardAI' script nahi lagi hui!</color> Name: " + col.name);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, soundRadius);
    }
}