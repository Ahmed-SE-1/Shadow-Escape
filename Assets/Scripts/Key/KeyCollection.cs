using UnityEngine;

public class KeyCollection : MonoBehaviour
{
    public AudioClip collectSound; 

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, transform.position);

            // NAYA CODE: Player ki inventory dhoondho aur key ko true kar do
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                inventory.hasSecretKey = true;
                GameUIManager.Instance.ShowAlert("Secret Room Key Found!", 2f);
            }

            Destroy(gameObject);
        }
    }
}