using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletShooter : ShootBase
{

    [Space(10)]

    [SerializeField] private GameObject projectile;

    [Space(10)]
    [SerializeField] private int noOfBulletAtOnce;
    [SerializeField] private int bulletDamage = 2;

    [Space(10)]

    [Header("SideAttacks")]
    [SerializeField] bool angleShoot;
    [SerializeField] Vector2 angleRangeToShoot = new Vector2(60f, 120f);
    float angleDifference;


    [Header("Bullets Pooling")]
    [SerializeField] int bulletCount;
    [SerializeField] private Transform parentObj;
    [SerializeField] private List<GameObject> poolProjectiles;


    protected override void Start()
    {
        base.Start();
        InitializeProjectile();
        if (angleShoot) SetAngleDifference();
        SetBulletDamage(0);
    }
    //powerupd properties changer
    public void IncrementBullet(int incAmt=1)
    {
        noOfBulletAtOnce+=incAmt;
        if (angleShoot)
        {
            SetAngleDifference();
        }
    }

    public void SetBulletDamage(float percentage)
    {
        int value = (int)(percentage * 0.01f * bulletDamage);
        bulletDamage += value;
        foreach (var bullet in poolProjectiles)
        {
            bullet.GetComponent<Bullet>().SetDamage(bulletDamage);
        }
    }
    void SetAngleDifference()
    {
        angleDifference = (angleRangeToShoot.y - angleRangeToShoot.x) / ((noOfBulletAtOnce!=0)?noOfBulletAtOnce:1);
    }

    //protected override void Update()
    //{
    //    base.Update();
    //}

    protected override void Shoot()
    {
        float angle = angleRangeToShoot.x;
        for (int i = 0; i <= noOfBulletAtOnce; i++)
        {
            GameObject bullet = GetBullet();
            
            if (angleShoot)
            {
                angle = angleRangeToShoot.x + i*angleDifference;
                Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                bullet.GetComponent<Bullet>().SetDir(dir);
                bullet.transform.position = transform.position;
            }
            else
            {
                bullet.transform.position = new Vector2(transform.position.x + (i - (noOfBulletAtOnce / 2f)) * 0.2f, transform.position.y);
            }
            bullet.SetActive(true);
        }
    }

    void InitializeProjectile() {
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
