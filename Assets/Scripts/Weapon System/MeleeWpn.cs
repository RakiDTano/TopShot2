using UnityEngine;

public class MeleeWpn : Weapon
{
    private float AttackRange;
    private float AttackSpeed;

    public override void Use()
    {
        Debug.Log("Slash");
        PlayAnimation();
    }

    private void PlayAnimation()
    {

    }
}
