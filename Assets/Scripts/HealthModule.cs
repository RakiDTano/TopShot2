using System;
using UnityEngine;
using UnityEngine.Rendering;

public class HealthModule
{
    public float maxHealth;
    public float currentHealth;
    public Action OnHealthZero;
 

    public void DecreaseHealth(float valueToDecrease)
    {
        currentHealth -= valueToDecrease;
        Debug.Log(currentHealth);
        if (currentHealth <= 0)
        {
            Death();
        }
    }

    public void IncreaseHealth(float valueToIncrease)
    {
       
        currentHealth += valueToIncrease;
    }

    public void Death()
    {
        OnHealthZero.Invoke();
    }

    public HealthModule(float initialHealth)
    {
        Debug.Log("Creating Health Pack");
        maxHealth = initialHealth;
        currentHealth = maxHealth;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}
