using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserShooter : ShootBase
{

    [Space(10)]
    [SerializeField] private int noOfLaserAtOnce;
    [SerializeField] private int maxLaserCount = 5;
    [Space(10)]
    [SerializeField] private float maxAngleRange = 30f;

    [Space(10)]
    [SerializeField] private Transform firePoint;

    [Space(10)]
    [Header("Laser Properties")]
    [SerializeField] float laserDamage;
    [SerializeField] float shootRange;
    [SerializeField] LayerMask layerToHit;

    public GameObject lineRendererObject;
    public Transform holderGameObject;
    public List<LineRenderer> lineRendererList;


    private void Awake()
    {
        InitializeLineRenderer();
    }
    protected override void Start()
    {
        IncrementLaserDamage(0);
    }
    protected override void Shoot()
    {
        for (int i = 0; i <= noOfLaserAtOnce; i++)
        {
            float angle = Mathf.RoundToInt(i - noOfLaserAtOnce / 2) * (maxAngleRange * 2 / ((noOfLaserAtOnce!=0)?noOfLaserAtOnce:1));
            //now add it with 90
            angle += 90f;
            Laser(angle);
        }
    }
    public void IncrementLaser(int amt)
    {
        noOfLaserAtOnce += amt;
    }
    public void IncrementLaserDamage(float percentage)
    {
        float newDamage = percentage * 0.01f * laserDamage;
        laserDamage += newDamage;
    }
    void Laser(float angle)
    {
        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
        RaycastHit2D[] ray = Physics2D.RaycastAll(transform.position, dir, shootRange, layerToHit);
        //draw ray
        LineRenderer lr = GetLineRenderer();
        if (lr != null)
        {
            lr.gameObject.SetActive(true);
            lr.SetPosition(0, Vector2.zero);
            lr.SetPosition(1, Vector2.zero + (dir * shootRange));
            if (ray.Length == 0) return;
            foreach (var enem in ray)
            {
                enem.collider.GetComponent<Enemy>().TakeDamage(laserDamage);
            }
        }
    }
    void InitializeLineRenderer()
    {
        for(int i = 0; i < maxLaserCount; i++)
        {
            GameObject lineRenerObj = Instantiate(lineRendererObject, holderGameObject);
            lineRendererList.Add(lineRenerObj.GetComponent<LineRenderer>());
            lineRenerObj.SetActive(false);
        }
    }

    LineRenderer GetLineRenderer()
    {
        foreach (LineRenderer lr in lineRendererList)
        {
            if (!lr.gameObject.activeInHierarchy) {
                Debug.Log("Lr: " + lr.gameObject.name);
                return lr; 
            }
        }
        return null;
    }
}
