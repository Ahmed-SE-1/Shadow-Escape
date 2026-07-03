using UnityEngine;

public class KeySpawnManager : MonoBehaviour
{
    [Header("Setup Settings")]
    public GameObject keyPrefab;       // Humara chabi ka prefab
    public Transform[] spawnPoints;   // Teeno rooms ke empty spawn points

    void Start()
    {
        SpawnKeyAtRandomLocation();
    }

    void SpawnKeyAtRandomLocation()
    {
        // Safety check: Agar points ya prefab assign nahi hain toh error na aaye
        if (spawnPoints.Length == 0 || keyPrefab == null)
        {
            Debug.LogWarning("KeySpawnManager: Please assign Key Prefab and Spawn Points in the Inspector!");
            return;
        }

        // 0 se lekar array ki length tak koi bhi random number chunna
        int randomIndex = Random.Range(0, spawnPoints.Length);

        // Selected random point par chabi ko spawn karna
        Instantiate(keyPrefab, spawnPoints[randomIndex].position, spawnPoints[randomIndex].rotation);
        
        
    }
}