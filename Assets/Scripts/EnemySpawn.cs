using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawn : MonoBehaviour
{
    public GameObject[] enemies;

    private void Awake()
    {
        SpwanEnemies();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpwanEnemies()
    {
        int enemyType = Random.Range(0, enemies.Length);
        Instantiate(enemies[enemyType],transform.position,Quaternion.identity);
    }
}
