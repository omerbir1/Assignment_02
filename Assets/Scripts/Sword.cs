using UnityEngine;

public class Sword : MonoBehaviour
{   
    public int damage;
    private static string EnemyTag = "Enemy";
    private static string PlayerTag = "Player";
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(EnemyTag))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            Health enemyHealth = other.GetComponent<Health>();
            if (enemyHealth == null || enemy == null)
            {
                return;
            }
            enemyHealth.TakeDamage(damage);
            enemy.TakeHit();
        }
        else if (other.CompareTag(PlayerTag))
        {
            Player player = other.GetComponent<Player>();
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth == null || player == null)
            {
                return;
            }
            playerHealth.TakeDamage(damage);
            player.TakeHit();
        }
    }
}
