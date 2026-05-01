using UnityEngine;
using UnityEngine.EventSystems;

public class Player : Chara , IDash
{
    [SerializeField] private Vector2 faceDirection;
    private Weapon currentWpnEquiped;

    private void Update()
    {
        moveDirection.x = Input.GetAxisRaw("Horizontal");
        moveDirection.y = Input.GetAxisRaw("Vertical");

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(
    new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z)
);

        faceDirection = (mousePos - transform.position).normalized;

        transform.up = faceDirection;

        //previous aiming mechanic (broken)
        //faceDirection = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        //transform.up = faceDirection;
        //faceDirection = faceDirection.normalized;

        //Rotate(faceDirection);

        Move();

        if (Input.GetKey(KeyCode.LeftShift))
        {
            ExecuteDash();
        }

        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
     
    }

    public void ExecuteDash()
    {
        Debug.Log("Dashing Forward");
      Rigidbody.AddForce(moveDirection * moveSpeed * 2); 
    }

    public override void Attack()
    {
        base.Attack();
        currentWpnEquiped.Use();
    }

    public void ChangeWpn(Weapon newWpn)
    {
        currentWpnEquiped = newWpn;
    }
}
