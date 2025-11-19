using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ShootBase : MonoBehaviour
{

    [Header("Shoot Property")]
    [SerializeField] protected float shootRate;
    float timer;
    protected virtual void Start()
    {
        timer = 1f / shootRate;
    }

    public void IncrementShootRate(float percentage=100f)
    {
        float value = percentage * 0.01f * shootRate;
        shootRate += value;

        if (shootRate > 50f)
        {
            shootRate = 50f;
        }

    }

    protected virtual void Update()
    {
        if (Time.time >= timer)
        {
            timer = Time.time + 1f / shootRate;
            Shoot();
        }
    }

    protected abstract void Shoot();


}
