using UnityEngine;

[CreateAssetMenu(menuName = "New Weapon")]
public class RangedWpn : Weapon
{
    [SerializeField] private Projectile projectilePrefab;
    //[SerializeField] private Transform WpnTip; weapon tip now inside player only 
    //[SerializeField] private GameObject projectilePrefb;
  public float fireRate;

    public override void Use(Transform WpnTip)
    {
        FindAnyObjectByType<AudioManager>().PlayFiringSounds(FiringSound);
        Projectile tempProjectile = GameObject.Instantiate(projectilePrefab, WpnTip.position, WpnTip.rotation);
        tempProjectile.Dmg = damage;
    }

    public float GetFireRate()
    {
        return fireRate;
    }

    //public RangedWpn(Projectile newProjectile, Transform newTip) Constructor no longer needed
   // {
      //  WpnTip = newTip;
       // projectilePrefab = newProjectile;
   // }
}
