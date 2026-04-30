using UnityEngine;

public class WeaponPickUp : PickUp
{
    [SerializeField] private Weapon[] weapons;

    public override void CollectPickup(Player player)
    {
        if (weapons.Length > 0)
        {
            Weapon randomWpn = weapons[Random.Range(0, weapons.Length)];

            player.ChangeWpn(randomWpn);
        }

        base.CollectPickup(player);
    }
}