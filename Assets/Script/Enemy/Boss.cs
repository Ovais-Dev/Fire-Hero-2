using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [System.Serializable]
    public class Organised
    {
        public string name;
        public Vector2 healthRange = new Vector2(10f, 30f);
        public Vector2[] enemyPos;
    }

    public GameObject enemyPrefab;
    public float individualOffset = 0.1f;

    [SerializeField] Organised[] enemyOrganiser;

    [Header("Extra Enemies")]
    [SerializeField] float timeToSpawn;
    [SerializeField] Vector2 minMaxVariation;

    float timer;

    List<GameObject> childEnemies = new List<GameObject>();
    bool checkAllEnemy = false;
    void Start()
    {
        SpawningSystemUsingUnitPositionList();
    }

    void Update()
    {
        checkAllEnemy = childEnemies.Find(e => e.activeSelf) == null;
        if (checkAllEnemy) { Destroy(gameObject); return; }
        if (timer <= 0)
        {
            timer = timeToSpawn + Random.Range(minMaxVariation.x, minMaxVariation.y);
            SpawnRandomListOfEnemies();
        }
        else
        {
            timer -= Time.deltaTime;
        }
    }

    public Vector2[] GetRandomEnemyPos(int i)
    {
        return enemyOrganiser[i].enemyPos;
    }

    public float GetRandomHealth(int i)
    {
        return Random.Range(enemyOrganiser[i].healthRange.x, enemyOrganiser[i].healthRange.y);
    }

    void SpawningSystemUsingUnitPositionList()
    {
        int i = Random.Range(0, enemyOrganiser.Length);
        foreach (var point in GetRandomEnemyPos(i))
        {
            GameObject newEnemy = Instantiate(enemyPrefab,transform);
            float randomHealth = GetRandomHealth(i);
            newEnemy.transform.position =(Vector2) transform.position + point + point * individualOffset;
            newEnemy.GetComponent<Enemy>().SetHealth(randomHealth);
            newEnemy.SetActive(true);
            newEnemy.GetComponent<EnemyMovement>().enabled = false;
            childEnemies.Add(newEnemy);
        }
    }

    void SpawnRandomListOfEnemies()
    {
        int randomEnemyListIndex = Random.Range(0, EndlessSpawner.instance.GetMaxWaveForEnemies());
        EndlessSpawner.instance.mainOffsets += new Vector2(0, 2f);
        EndlessSpawner.instance.SpawningSystemUsingUnitPositionList(randomEnemyListIndex);
    }
}
