using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class Organised
{
    public string name;
    public Vector2 healthRange = new Vector2(10f, 30f);
    public Vector2[] enemyPos;
}
public class SpawningOrganiser : MonoBehaviour
{
    public float timeBetweenEnemies = 4f;
    public float minVariation = -1, maxVariation = 1;

    float[] timeBetweenEnemiesForGameSet;

    [SerializeField] Organised[] enemyOrganiser;


    float totalTimer;
    private void Awake()
    {
        timeBetweenEnemiesForGameSet = new float[enemyOrganiser.Length];
        for(int i = 0; i < timeBetweenEnemiesForGameSet.Length; i++)
        {
            float newTime = timeBetweenEnemies + Random.Range(minVariation, maxVariation);
            timeBetweenEnemiesForGameSet[i] = newTime;
            totalTimer += newTime;
            TimerManagerSet.instance.SetTimer(totalTimer);
        }
    }

    public float GetNextTime(int i)
    {
        return timeBetweenEnemiesForGameSet[i];
    }

    public float GetRandomHealth(int i)
    {
       return Random.Range(enemyOrganiser[i].healthRange.x,enemyOrganiser[i].healthRange.y);
    }
    //public float GetMaxHealth(int i)
    //{
    //    return enemyOrganiser[i].healthRange.y;
    //}
    public Vector2[] GetEnemyPositons(int i)
    {
        return enemyOrganiser[i].enemyPos;
    }

    public int GetTotalWave()
    {
        return enemyOrganiser.Length;
    }

}
