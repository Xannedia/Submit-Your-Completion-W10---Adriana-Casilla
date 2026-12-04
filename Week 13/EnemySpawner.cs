using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public float spawnInterval = 1.5f;
    public bool isSpawning = true;

    private float nextSpawnTime;

        void Start()
    {
        Debug.Log("EnemySpawner is active on: '" + gameObject.name + "' | Has Collider2D: " + (GetComponent<Collider2D>() != null));
    }

    void Update()
    {
        if (!isSpawning) return;

        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            return;
        }

        if (Time.time >= nextSpawnTime)
        {
            int randomIndex = Random.Range(0, enemyPrefabs.Length);
            GameObject selectedEnemy = enemyPrefabs[randomIndex];

            if (selectedEnemy != null)
            {
                // Force Z = 0 so it never spawns behind the background or camera
                Vector3 spawnPos = new Vector3(transform.position.x, transform.position.y, 0f);
                GameObject spawned = Instantiate(selectedEnemy, spawnPos, Quaternion.identity);
                spawned.SetActive(true);
            }

            nextSpawnTime = Time.time + spawnInterval;
        }
    }

       private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (EnemySpawner spawner in FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None))
            {
                spawner.isSpawning = false;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (EnemySpawner spawner in FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None))
            {
                spawner.isSpawning = true;
            }
        }
    }
}
