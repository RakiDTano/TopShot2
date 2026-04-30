using UnityEngine;

public abstract class Weapon : ScriptableObject
{
    [SerializeField] protected float damage;
    [SerializeField] protected AudioClip FiringSound;

    public abstract void Use(Transform WpnTip);
}
