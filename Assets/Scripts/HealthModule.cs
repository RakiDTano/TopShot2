using UnityEngine;
using UnityEngine.Rendering;

public class HealthModule
{
    public float maxHealth;
    public float currentHealth;
    public float initialHealth;

    public void DecreaseHealth(float valueToDecrease)
    {
        currentHealth += valueToDecrease;
    }

    public void IncreaseHealth(float valueToIncrease)
    {
       
        currentHealth += valueToIncrease;
    }

    public void Death()
    {

    }

    public HealthModule()
    {
        Debug.Log("Creating Health Pack");
        maxHealth = initialHealth;
        currentHealth = maxHealth;
    }
}
