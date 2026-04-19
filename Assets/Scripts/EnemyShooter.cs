using System.Collections;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float minShootTime = 1.5f;
    [SerializeField] private float maxShootTime = 3.5f;

    private void Start()
    {
        StartCoroutine(StartShootingWithDelay());
    }

    private IEnumerator StartShootingWithDelay()
    {
        yield return new WaitForSeconds(Random.Range(0.2f, 1.2f));
        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minShootTime, maxShootTime);
            yield return new WaitForSeconds(waitTime);
            Shoot();
        }
    }

    private void Shoot()
    {
        Instantiate(enemyBulletPrefab, firePoint.position, firePoint.rotation);
    }
}