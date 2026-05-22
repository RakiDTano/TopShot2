using UnityEngine;

public class NukePickUp : PickUp
{
    public override void CollectPickup(Player player)
    {
        if (NukeManager.Instance != null)
            NukeManager.Instance.AddNukePickup();

        base.CollectPickup(player);
    }
}