using UnityEngine;
public class EnemySpawn : MonoBehaviour
{
    public GameObject[] enemies;

    private void Awake()
    {
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        int enemyType = Random.Range(0, enemies.Length);
        if (enemies.Length == 0 || enemies[enemyType] == null)
        {
            Debug.Log("Enemy not found to spawn");
            return;
        }
        Instantiate(enemies[enemyType],transform.position,Quaternion.identity);
    }
}
