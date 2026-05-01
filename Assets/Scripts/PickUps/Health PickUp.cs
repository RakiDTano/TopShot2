using UnityEngine;

public class HealthPickUp : PickUp
{
    [SerializeField] float HealthAmount;
    public override void CollectPickup(Player player)
    {
        player.health.IncreaseHealth(HealthAmount);
        base.CollectPickup(player);
    }
}
