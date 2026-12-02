using UnityEngine;

public class Sword : MonoBehaviour
{
    public int damage = 50; 
    private static string EnemyTag = "Enemy";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(EnemyTag))
            return;

        Health enemyHealth = other.GetComponent<Health>();
        if (enemyHealth == null)
        {
            return;
        }
        enemyHealth.TakeDamage(damage);
    }

}
