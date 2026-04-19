using UnityEngine;

public class EnemyNotifier : MonoBehaviour
{
    private EnemySpawner spawner;
    private bool alreadyNotified = false;

    public void SetSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    private void OnDestroy()
    {
        if (alreadyNotified) return;

        alreadyNotified = true;

        if (spawner != null)
        {
            spawner.EnemyDestroyed();
        }
    }
}