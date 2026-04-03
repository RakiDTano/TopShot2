using UnityEngine;

public abstract class Chara : MonoBehaviour
{
    public HealthModule health;
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected Rigidbody2D Rigidbody;
    [SerializeField] protected Vector2 moveDirection;

    public virtual void Start()
    {
        health = new HealthModule();
        health.currentHealth = 100;

        Debug.Log(health.currentHealth);
    }

    public void Move()
    {
        Rigidbody.AddForce(moveDirection*moveSpeed*Time.fixedDeltaTime);
    }

    public void Rotate(Vector3 direction)
    {
        transform.up = direction;
    }

    public virtual void Attack()
    {
        
    }
                                  
}
