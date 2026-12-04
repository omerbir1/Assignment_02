using UnityEngine;

public class Health : MonoBehaviour
{
    public int startHealth = 100;
    

    private int currentHealth;

    void Awake()
    {
        if (startHealth <= 0)
        {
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
