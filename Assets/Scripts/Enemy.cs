using UnityEngine;

public class Enemy : Chara
{
    [SerializeField] private Transform playerTransformRef;
    [SerializeField] private Vector2 playPosition;

    public override void Start()
    {
        playerTransformRef = FindAnyObjectByType<Player>().transform;

    }

    public virtual void Update()
    {
        moveDirection = playerTransformRef.position - transform.position;
        moveDirection = moveDirection.normalized;

        transform.up = moveDirection;


        Move();

    }







}
