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
        if (enemies.Length == 0 )
        {
            Debug.Log("There is no enemy prefabs in the script");
            return;
        }
        int enemyType = Random.Range(0, enemies.Length);
        if (enemies[enemyType] == null)
        {
            Debug.Log("Enemy not found to spawn");
            return;
        }
        Instantiate(enemies[enemyType],transform.position,Quaternion.identity);
    }
}
