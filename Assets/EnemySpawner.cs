using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemyCount = 20;
    public float spawnRange = 50.0f;

    
 
    // Start is called before the first frame update
    void Start()
    {
        SpawnEnimies();
    }


    void SpawnEnimies()
    {
        for (int i = 0; i <enemyCount; i++)
        {

            Vector3 randomPosition = new Vector3(
                Random.Range(-spawnRange, spawnRange), 1f,
                Random.Range(-spawnRange, spawnRange));

            GameObject enemy = Instantiate(enemyPrefab, randomPosition, transform.rotation);
            enemy.tag = "enemy";        
        
        }

        

    }
}
