using UnityEngine;

public class ShootingEnemy : Enemy
{
    [SerializeField] private Projectile ProjectilePrefb;
    [SerializeField] private Transform FirePointL;
    [SerializeField] private Transform FirePointR;

    [SerializeField] private float FireRate;
    private float nextFireTime;

    public override void Start()
    {
        base.Start();
    }

    public override void Attack()
    {
        if (!playerRef || !playerRef.gameObject.activeInHierarchy)
            return;

        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + FireRate;

        Shoot(FirePointL);
        Shoot(FirePointR);
    }
    private void Shoot(Transform firePoint)
    {
        Vector2 direction = (playerRef.transform.position - firePoint.position).normalized;

       
        Quaternion rot = Quaternion.FromToRotation(Vector3.up, direction);

        Instantiate(ProjectilePrefb, firePoint.position, rot);
    }
    public override void Update()
    {
        base.Update();
        
    }


}
