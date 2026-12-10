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
}
