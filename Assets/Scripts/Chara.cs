using UnityEngine;

public class Chara : MonoBehaviour
{
    public HealthModule health;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody2D Rigidbody;
    [SerializeField] public Vector2 moveDirection;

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

    

    public void Attack()
    {

    }

}
