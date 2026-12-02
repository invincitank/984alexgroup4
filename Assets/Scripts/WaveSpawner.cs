using UnityEngine;
public class WaveSpawner : MonoBehaviour
{
    public Enemy[] enemyPrefabs;
    public PlayerScript leftPlayer;           
    public PlayerScript rightPlayer;           
    int enemiesLeft;
    void Update()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        enemiesLeft = enemies.Length;
        if(enemiesLeft <= Random.Range(1,4))
        {
            SpawnWave();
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