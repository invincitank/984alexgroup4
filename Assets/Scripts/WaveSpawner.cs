using UnityEngine;
public class WaveSpawner : MonoBehaviour
{
    public Enemy[] enemyPrefabs;
    public float timeBetweenWaves = 10f; // f = sec
    public Player leftPlayer;           
    public Player rightPlayer;           
    float waveTimer;
    void Update()
    {
        waveTimer -= Time.deltaTime;
        if (waveTimer <= 0) // instant waves, no point giving them a breather at the start
        {
            SpawnWave();
            waveTimer = timeBetweenWaves;
        }
    }
    void SpawnWave()
    {
        for (int i = 0; i < 8; i++)
        {
            int type = Random.Range(0, enemyPrefabs.Length);
            float distance = 1.2f + (7 - i) * 1.6f;
            Enemy left = Instantiate(enemyPrefabs[type]);
            left.Setup(distance, false, leftPlayer);
            Enemy right = Instantiate(enemyPrefabs[type]);
            right.Setup(distance, true, rightPlayer);
        }
    }
}