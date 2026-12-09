using UnityEngine;

public class Sword : MonoBehaviour
{
    public int damage;
    private static string EnemyTag = "Enemy";
    private static string PlayerTag = "Player";
    private static string HandleTakeHit = "HandleTakeHit";


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(EnemyTag) || other.CompareTag(PlayerTag))
        {
            Health targetHealth = other.GetComponent<Health>();
            if (targetHealth == null)
            {
                Debug.Log("Target has no health component");
                return;
            }
            if(targetHealth.IsDead())
                return;
            targetHealth.TakeDamage(damage);
            other.SendMessage(HandleTakeHit,SendMessageOptions.RequireReceiver);

        }
    }
    /*
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(EnemyTag) || other.CompareTag(PlayerTag))
        {
            Health targetHealth = other.GetComponent<Health>();
            if (targetHealth == null)
            {
                Debug.Log("Target has no health component");
                return;
            }
            if(targetHealth.IsDead())
                return;
            targetHealth.TakeDamage(damage);
            if (other.CompareTag(EnemyTag))
            {
                Enemy enemy = other.GetComponent<Enemy>();
                if (enemy == null)
                {
                    Debug.Log("Enemy component not found to take hit");
                    return;
                }
                enemy.Take_Hit();
            }
            else if (other.CompareTag(PlayerTag))
            {
                Player player = other.GetComponent<Player>();
                if (player == null)
                {
                    Debug.Log("Player component not found to take hit");
                    return;
                }
                player.Take_Hit();
            }

        }
    }
    */
}
