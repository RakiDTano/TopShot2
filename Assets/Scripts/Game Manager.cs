using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Weapon sword;
    private Weapon rifle;
    private Player playerChara;


    private void Start()
    {

        playerChara = FindAnyObjectByType<Player>();

        sword = new MeleeWpn();
        rifle = new RangedWpn();

        playerChara.ChangeWpn(sword);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playerChara.ChangeWpn(sword);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            playerChara.ChangeWpn(rifle);
        }
       
    }
}