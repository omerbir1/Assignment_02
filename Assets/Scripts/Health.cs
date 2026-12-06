using UnityEngine;

public class Health : MonoBehaviour
{
    public int startHealth = 100;
    private int currentHealth;

    void Awake()
    {
        if (startHealth <= 0)
        {
            Debug.Log("Start health must be greater than 0, correcting: start health = 100;");
            startHealth = 100;
        }
        currentHealth = startHealth;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead())
            return;

        currentHealth -= amount;
        if (currentHealth < 0)
            currentHealth = 0;      
        Debug.Log($"{name} health: {currentHealth}");

    }
}
