using UnityEngine;

public class RangedWpn : Weapon
{

    [SerializeField] private GameObject projectilePrefb;
    [SerializeField] private float fireRate;

    public override void Use()
    {
        Debug.Log("Pew Pew");
    }

    
}
