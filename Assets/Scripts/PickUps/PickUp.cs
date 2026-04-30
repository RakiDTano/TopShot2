using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] private AudioClip PickUpSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.attachedRigidbody.CompareTag("Player"))
        {
            Player temporaryPlayer = collision.attachedRigidbody.GetComponent<Player>();
            CollectPickup(temporaryPlayer);
        }
    }

    public virtual void CollectPickup(Player player)
    {
     
        FindAnyObjectByType<AudioManager>().PlayPickUpSound(PickUpSound);
        Destroy(gameObject);
    }
}
