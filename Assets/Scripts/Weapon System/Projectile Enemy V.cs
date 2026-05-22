using UnityEngine;

public class ProjectileEnemyV : MonoBehaviour
{
    [SerializeField] private float ProjectileSpeed;
    [SerializeField] private Rigidbody2D ProjectileRb;
    public float Dmg;

    void Start()
    {
        ProjectileRb.linearVelocity = transform.up * ProjectileSpeed;
        Destroy(gameObject, 10);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().health.DecreaseHealth(Dmg);
        }

        Destroy(gameObject);
    }

}
