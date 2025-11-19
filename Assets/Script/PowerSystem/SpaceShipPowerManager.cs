using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceShipPowerManager : MonoBehaviour
{
    [SerializeField] private Transform front;
    private int front_index;
    [SerializeField] private Transform side;
    private int side_index;
    [SerializeField] private Transform laser;
    private int laser_index;
    [SerializeField] private Transform miniShooter;
    private int mini_index;
    [SerializeField] private Transform shield;

    MiniShooter[] miniShooters;

    // Start is called before the first frame update
    void Start()
    {
        miniShooters  = miniShooter.GetComponentsInChildren<MiniShooter>();


        side.gameObject.SetActive(false);
        shield.gameObject.SetActive(false);
        laser.gameObject.SetActive(false);
        miniShooter.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Shield()
    {
        shield.gameObject.SetActive(true);
    }
    public void RateIncrease()
    {
        front.GetComponent<BulletShooter>().IncrementShootRate(50f);
        side.GetComponent<BulletShooter>().IncrementShootRate();
        laser.GetComponent<LaserShooter>().IncrementShootRate();
        SoundManager.instance.ShootSoundRateIncrease(20f);
        SoundManager.instance.LaserSoundRateIncrease(10f);
        foreach (var mini in miniShooters)
        {
            mini.IncrementShootRate();
        }
    }
    public void DamageIncrease()
    {
        front.GetComponent<BulletShooter>().SetBulletDamage(400);
        side.GetComponent<BulletShooter>().SetBulletDamage(400);
        laser.GetComponent<LaserShooter>().IncrementLaserDamage(400);
        foreach (var mini in miniShooters)
        {
            mini.IncrementDamage(400);
        }
    }
    public void Front()
    {
        front_index++;
        switch (front_index)
        {
            case 1:
                front.GetComponent<BulletShooter>().IncrementBullet();
                break;
            case 2:
                front.GetComponent<BulletShooter>().IncrementBullet();
                break;
            case 3:
                front.GetComponent<BulletShooter>().IncrementBullet(-1);
                front.GetComponent<BulletShooter>().SetBulletDamage(500);
                break;
            case 4:
                front.GetComponent<BulletShooter>().IncrementBullet();
                break;
            case 5:
                front.GetComponent<BulletShooter>().IncrementBullet();
                break;
        }
    }
    public void Side()
    {
        side_index++;
        switch (side_index)
        {
            case 1:
                side.gameObject.SetActive(true);
                break;
            case 2:
            case 4:
                side.GetComponent<BulletShooter>().IncrementBullet(2);
                break;
            case 3:
                side.GetComponent<BulletShooter>().IncrementBullet(-2);
                side.GetComponent<BulletShooter>().SetBulletDamage(500);
                break;
            default:
                Debug.Log("Do nothing");
                break;
        }
    }
    public void Laser()
    {
        laser_index++;
        switch (laser_index)
        {
            case 1:
                laser.gameObject.SetActive(true);
                SoundManager.instance.ActivateLaserEffect();
                break;
            case 2:
            case 3:
            case 5:
            case 6:
                laser.GetComponent<LaserShooter>().IncrementLaser(2);
                break;
            case 4:
                laser.GetComponent<LaserShooter>().IncrementLaser(-4);
                laser.GetComponent<LaserShooter>().IncrementLaserDamage(500);
                break;
            default:
                Debug.Log("Do Nothing");
                break;

        }
    }
    public void MiniShooter()
    {
        mini_index++;
        switch (mini_index)
        {
            case 1:
                miniShooter.gameObject.SetActive(true);
                break;
            case 2:
            case 3:
            case 5:
            case 6:
                
                foreach(var mini in miniShooters)
                {
                    mini.IncrementBullet(2);
                }
                break;
            case 4:
                foreach (var mini in miniShooters)
                {
                    mini.IncrementBullet(-2);
                    mini.IncrementDamage(400);
                }
                break;
        }
    }
}
