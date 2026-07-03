using UnityEngine;

public class CoinThrower : MonoBehaviour
{
    [Header("Throw Settings")]
    public GameObject coinPrefab;     // Jo Prefab humne banaya tha
    public Transform throwPoint;      // Jo empty object banaya hai
    public float throwForce = 8f;     // Aage phenkne ki taqat
    public float upwardForce = 4f;    // Hawa mein oopar uchalne ki taqat

    [Header("Cooldown Settings")]
    public float cooldownTime = 15f;  // 15 se 20 second ka wait time (Aap Inspector se change kar sakte hain)
    private float nextThrowTime = 0f; // Code ko yaad rakhne ke liye ke agla throw kab allowed hai

    public void ThrowCoin()
    {
        // Check karein kya cooldown (wait time) khatam ho chuka hai
        if (Time.time >= nextThrowTime)
        {
            // 1. ThrowPoint ki jagah par Coin ka model spawn karo
            GameObject newCoin = Instantiate(coinPrefab, throwPoint.position, throwPoint.rotation);
            
            // 2. Coin par force lagao taake wo aage aur oopar ki taraf fly kare
            Rigidbody coinRb = newCoin.GetComponent<Rigidbody>();
            if (coinRb != null)
            {
                // Direction set kar rahe hain (Samne + Oopar)
                Vector3 forceDirection = throwPoint.forward * throwForce + throwPoint.up * upwardForce;
                
                // Force apply karo
                coinRb.AddForce(forceDirection, ForceMode.Impulse);
                
                // Hawa mein ghoomne (spin) ka effect
                coinRb.AddTorque(new Vector3(Random.Range(0, 100), Random.Range(0, 100), Random.Range(0, 100)));
            }

            // 3. Agla coin phenkne ka time set karo (Current Time + 15 Seconds)
            nextThrowTime = Time.time + cooldownTime;
           
        }
        else
        {
            // Agar cooldown chal raha hai, toh player ko batayein kitna time baqi hai
            float remainingTime = nextThrowTime - Time.time;
       


        GameUIManager.Instance.ShowAlert("Wait! Next coin ready in " + Mathf.Ceil(remainingTime) + "s.", 1.5f);
        }
    }
}