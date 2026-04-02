using UnityEngine;
using UnityEngine.EventSystems;

public class Player : Chara
{
    private void Update()
    {
        moveDirection.x = Input.GetAxisRaw("Horizontal");
        moveDirection.y = Input.GetAxisRaw("Vertical");
        Move();

    }
}
