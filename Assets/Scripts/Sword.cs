using UnityEngine;

public class Sword : MonoBehaviour
{
    public int damage = 20; 
    private static string EnemyTag = "Enemy";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Skeleton enemy = collision.GetComponent<Skeleton>();
        Debug.Log("hit");
        if (enemy != null && enemy.CompareTag(EnemyTag))
        {
            enemy.TakeDamage(damage);
        }
    }
}
