using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniShooter : ShootBase
{
    [Space(10)]

    [SerializeField] private GameObject projectile;
    [SerializeField] private int bulletDamage;
    [SerializeField] Vector2 bulletSpawnOffset = Vector2.up * 1f;

    [Space(10)]
    [SerializeField] private int noOfBulletAtOnce;
    [Space(10)]

    [Header("Wide Settings")]
    [SerializeField] float maxAngleRange = 20f;


    [Header("Bullets Pooling")]
    [SerializeField] int bulletCount;
    [SerializeField] private Transform parentObj;
    [SerializeField] private List<GameObject> poolProjectiles;

    protected override void Start()
    {
        base.Start();
        InitializeProjectile();
        IncrementDamage(0);
    }
    protected override void Shoot()
    {
        for (int i = 0; i <= noOfBulletAtOnce; i++)
        {
            float angle = Mathf.RoundToInt(i - noOfBulletAtOnce/ 2) * (maxAngleRange * 2 / ((noOfBulletAtOnce != 0) ? noOfBulletAtOnce : 1));
            //now add it with 90
            angle += 90f;
            ShootCall(angle);
        }
    }
    public void IncrementBullet(int amt)
    {
        noOfBulletAtOnce += amt;
    }
    public void IncrementDamage(float percentage)
    {
        int newDamageValue = (int)(bulletDamage * 0.01f * percentage);
        bulletDamage += newDamageValue;
        foreach(var bullet in poolProjectiles)
        {
            bullet.GetComponent<Bullet>().SetDamage(bulletDamage);
        }
    }

    void ShootCall(float angle)
    {
        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
        GameObject bullet = GetBullet();
        bullet.GetComponent<Bullet>().SetDir(dir);
        bullet.transform.position = transform.position + (Vector3)bulletSpawnOffset;
        bullet.SetActive(true);
    }
    void InitializeProjectile()
    {
        for (int i = 0; i < bulletCount; i++)
        {
            GameObject proj = Instantiate(projectile, parentObj);
            proj.GetComponent<Bullet>().SetDamage(bulletDamage);
            poolProjectiles.Add(proj);
            proj.SetActive(false);
            proj.transform.position = transform.position;
        }
    }

    GameObject GetBullet()
    {
        foreach (GameObject proj in poolProjectiles)
        {
            if (proj.activeInHierarchy == false)
            {
                return proj;
            }
        }
        return MakeNewBullet();
    }
    GameObject MakeNewBullet()
    {
        GameObject proj = Instantiate(projectile, parentObj);
        proj.GetComponent<Bullet>().SetDamage(bulletDamage);
        poolProjectiles.Add(proj);
        proj.SetActive(false);
        proj.transform.position = transform.position;
        return proj;
    }
}
