using UnityEngine;

public class ExplosiveEnemy : Enemy
{
    [SerializeField] private int Damage = 25;


    public override void Start()
    {
        base.Start();
    }


    public override void Update()
    {
        if (Vector2.Distance(transform.position, playerRef.transform.position) > 10)
        {
            moveSpeed = 200;
        }
        else
        {
            moveSpeed = 150;
        }

        base.Update();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();

        if (player != null)
        {
            Instantiate(ExplosionParticle, transform.position, Quaternion.identity);
            player.health.DecreaseHealth(Damage);
            FindAnyObjectByType<GameManager>().RemoveEnemyFromList(this);
            Destroy(gameObject);
        }

    }
}
