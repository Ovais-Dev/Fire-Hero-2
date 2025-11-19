using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(SpawningOrganiser))]
public class EndlessSpawner : MonoBehaviour
{

    public static EndlessSpawner instance;

    [Header("Spawning Controls")]
    public GameObject enemy;
    public GameObject bossEnemy;
    public Vector2 mainOffsets;
    public float individualOffset = 0.1f;

    [Header("PoolingSystem")]
    public int maxPoolCount = 30;
    public Transform enemyHolder;
    [HideInInspector]public List<GameObject> enemyList;

    SpawningOrganiser spawningOrgainser;
    int waveCount = 0;

    float timeBetweenSpawning;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        spawningOrgainser = GetComponent<SpawningOrganiser>();
        InitializePoolingObjects();
        timeBetweenSpawning = spawningOrgainser.GetNextTime(waveCount);
       // InvokeRepeating(nameof(SpawningSystemUsingUnitPositionList), spawningOrgainser.timeBetweenEnemies,spawningOrgainser.timeBetweenEnemies);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.gameState != GameState.Play) return;
        if (waveCount >= spawningOrgainser.GetTotalWave())
        {
            //GameManager.instance.gameState = GameState.Over;
            return;
        }
        if (timeBetweenSpawning <= 0)
        {
            SpawningSystemUsingUnitPositionList(waveCount);
            waveCount++;
            if (waveCount >= spawningOrgainser.GetTotalWave()) { 
                GameManager.instance.lastWave = true;
                CameraController.instance.SetSize(20f);
                FindObjectOfType<Player>().SetXClampPos();
                Invoke(nameof(BossArrival),Random.Range(0.5f,1.2f));
                return; 
            }
            timeBetweenSpawning = spawningOrgainser.GetNextTime(waveCount);
        }
        else
        {
            timeBetweenSpawning -= Time.deltaTime;  
        }
    }
    void BossArrival()
    {
        Instantiate(bossEnemy, mainOffsets, Quaternion.identity,enemyHolder);
    }
    public void SpawningSystemUsingUnitPositionList(int unit)
    {
        foreach(var point in spawningOrgainser.GetEnemyPositons(unit))
        {
            GameObject newEnemy= GetEnemy();
            float randomHealth = spawningOrgainser.GetRandomHealth(unit);
            newEnemy.transform.position = point+point*individualOffset + mainOffsets;
            newEnemy.GetComponent<Enemy>().SetHealth(randomHealth);
            newEnemy.SetActive(true);
        }
    }
    public int GetMaxWaveForEnemies()
    {
        return waveCount - 1;
    }

    void InitializePoolingObjects()
    {
        for(int i = 0; i< maxPoolCount; i++)
        {
            GameObject newEnemy = Instantiate(enemy, enemyHolder);
            enemyList.Add(newEnemy);
            newEnemy.SetActive(false);
        }
    }

    public GameObject GetEnemy()
    {
        foreach (GameObject enem in enemyList)
        {
            if (!enem.activeInHierarchy) { return enem; }
        }
        return CreateGameObject();
    }

    GameObject CreateGameObject()
    {
        GameObject newEnemy = Instantiate(enemy, enemyHolder);
        enemyList.Add(newEnemy);
        newEnemy.SetActive(false);
        return newEnemy;
    }
}
