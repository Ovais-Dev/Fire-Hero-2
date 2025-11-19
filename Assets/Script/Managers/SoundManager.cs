using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] AudioSource powerActivationSfx;

    [SerializeField] GameObject popSoundEffect;
    [SerializeField] GameObject laserShootEffect;


    
    private void Awake()
    {
        instance = this;
    }
   
    void Start()
    {
        GameManager.instance.powerAction += () => powerActivationSfx.Play();
        laserShootEffect.SetActive(false);
    }

    public void ActivateLaserEffect()
    {
        laserShootEffect.SetActive(true);
    }

    public void ShootSoundRateIncrease(float percentage)
    {
        popSoundEffect.GetComponent<SoundLoop>().IncrementShootRate(percentage);
    }
    public void LaserSoundRateIncrease(float percentage)
    {
        laserShootEffect.GetComponent<SoundLoop>().IncrementShootRate(percentage);
    }
}
