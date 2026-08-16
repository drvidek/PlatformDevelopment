using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Enemy prefab;
    public float spawnInterval = 0.5f;
    public float enemySpeedMin = 0.25f, enemySpeedMax = 0.75f;
    private List<Enemy> enemiesActive = new();

    // Update is called once per frame
    void Update()
    {
        // Quick and dirty timer
        if (Time.time % spawnInterval < Time.deltaTime)
        {
            SpawnEnemy();
        }

        foreach (var enemy in enemiesActive)
        {
            enemy.Move();
        }
    }

    void SpawnEnemy()
    {
        var enemy = Instantiate(prefab);
        enemy.Initialise(Random.Range(enemySpeedMin, enemySpeedMax));
        enemiesActive.Add(enemy);
        enemy.onDestroy += () => enemiesActive.Remove(enemy);
        enemy.transform.position = Random.insideUnitCircle.normalized * 5f;
    }
}
