using UnityEngine;

public class ShootingEnemy : Enemy
{
    [SerializeField] private ProjectileEnemyV projectilePrefab;

    [SerializeField] private Transform firePointL;
    [SerializeField] private Transform firePointR;

    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private float stopDistance = 6f;

    private float nextFireTime;

    public override void Update()
    {
        if (playerRef == null)
            return;

        float distance = Vector2.Distance(transform.position, playerRef.transform.position);

        Vector2 direction =
            (playerRef.transform.position - transform.position).normalized;

        transform.up = direction;

       
        if (distance > stopDistance)
        {
            moveDirection = direction;
            Move();
        }

        
        if (distance <= attackRange)
        {
            Attack();
        }
    }

    public override void Attack()
    {
        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + fireRate;

        Shoot(firePointL);
        Shoot(firePointR);
    }

    private void Shoot(Transform firePoint)
    {
        Vector2 direction =
            (playerRef.transform.position - firePoint.position).normalized;

        Quaternion rot =
            Quaternion.FromToRotation(Vector3.up, direction);

        Instantiate(projectilePrefab, firePoint.position, rot);
    }
}