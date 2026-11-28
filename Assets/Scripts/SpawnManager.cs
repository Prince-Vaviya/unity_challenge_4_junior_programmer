using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    private float spawnRange = 9f;
    void Start()
    {
        Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
    }

    private Vector3 GenerateSpawnPosition(){
        float spawnX = Random.Range(spawnRange, spawnRange);
        float spawnZ = Random.Range(spawnRange, spawnRange);

        Vector3 spawnPos = new Vector3(spawnX, 1, spawnZ);

        return spawnPos;
    }

    void Update()
    {
        
    }
}