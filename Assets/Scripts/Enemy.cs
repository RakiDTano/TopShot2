using UnityEngine;

public class Enemy : Chara
{
    [SerializeField] protected Player playerRef;
    [SerializeField] private Vector2 playPosition;
    [SerializeField] protected GameObject ExplosionParticle;

    public override void Start()
    {

        base.Start();
        health.OnHealthZero += ReactToDeath;

        playerRef = FindAnyObjectByType<Player>();

    }

    public virtual void Update()
    {
        if (playerRef == null)
        {
            return;
        }

        moveDirection = playerRef.transform.position - transform.position;
        moveDirection = moveDirection.normalized;

        transform.up = moveDirection;

        Move();

        if (Vector2.Distance(transform.position, playerRef.transform.position) < 2)
        {
            Attack();
        }

    }

    public override void Attack()
    {
        if (playerRef.gameObject.activeInHierarchy)
        {
           
        }

     }

    private void ReactToDeath()
    {
        Instantiate(ExplosionParticle,transform.position,Quaternion.identity);
        Destroy(gameObject);
        FindAnyObjectByType<GameManager>().RemoveEnemyFromList(this);

    }
}
