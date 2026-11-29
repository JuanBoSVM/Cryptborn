using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> m_EnemyPrefabs = new List<GameObject>();

    [SerializeField]
    [Min(0.1f)]
    private float m_TimeBetweenSpawns = 5f;

    private void Start()
    {
        if (m_EnemyPrefabs == null || m_EnemyPrefabs.Count == 0)
        {
            Debug.LogError("Spawner has no enemy prefabs assigned.", this);
            return;
        }

        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(m_TimeBetweenSpawns);

            GameObject enemyPrefab = m_EnemyPrefabs[Random.Range(0, m_EnemyPrefabs.Count)];
            if (enemyPrefab == null)
            {
                Debug.LogError("Spawner contains an unassigned enemy prefab.", this);
                continue;
            }

            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        }
    }
}
