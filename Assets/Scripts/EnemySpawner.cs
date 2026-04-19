using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxEnemies = 5;
    [SerializeField] private float spawnRangeX = 8f;
    [SerializeField] private float spawnY = 4.5f;

    private int currentEnemies = 0;
    private bool isShuttingDown = false;

    private void Start()
    {
        for (int i = 0; i < maxEnemies; i++)
        {
            SpawnEnemy();
        }
    }

    private void OnApplicationQuit()
    {
        isShuttingDown = true;
    }

    private void OnDestroy()
    {
        isShuttingDown = true;
    }

    public void EnemyDestroyed()
    {
        if (isShuttingDown) return;

        currentEnemies--;

        if (currentEnemies < maxEnemies)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        if (isShuttingDown) return;

        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner: enemyPrefab no está asignado.");
            return;
        }

        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        EnemyNotifier notifier = newEnemy.GetComponent<EnemyNotifier>();
        if (notifier != null)
        {
            notifier.SetSpawner(this);
        }

        currentEnemies++;
    }
}