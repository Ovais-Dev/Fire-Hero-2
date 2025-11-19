using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public class Bullet : BulletBase
{
    

    [Header("Bullet Property")]
    [SerializeField] private float bulletSpeed;

    Vector2 dir = Vector2.up;

    Renderer rend;
    TrailRenderer trail;
    private void Awake()
    {
        rend = GetComponent<Renderer>();
        trail = GetComponentInChildren<TrailRenderer>();
        trail.enabled = false;
    }

    public override void Start()
    {

    }

    public override void Update()
    {
        base.Update();
        MoveAbove();
    }

    void MoveAbove()
    {
        transform.Translate(dir * bulletSpeed * Time.deltaTime);
    }

    public void SetDir(Vector2 dir)
    {
        this.dir = dir.normalized;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy>().TakeDamage(damageAmt);
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
       // rend = GetComponent<Renderer>();
        Camera cam = Camera.main;
        float height = cam.orthographicSize * 2f;
        float width = height * 9f / 16;

        Vector2 camPos = cam.transform.position;
        Vector2 camMin = camPos - new Vector2(width / 2f, height / 2f);
        Vector2 camMax = camPos + new Vector2(width / 2f, height / 2f);

        Bounds bound = rend.bounds;
        if(bound.max.x<camMin.x||bound.max.y<camMin.y 
            || bound.min.x>camMax.x || bound.min.y > camMax.y)
        {
            gameObject.SetActive(false);
        }
        else
        {
        Invoke(nameof(EnablingTrailRenderer), 0.2f);

        }

    }

    void EnablingTrailRenderer()
    {
        trail.enabled = true;
    }

    private void OnBecameInvisible()
    {
        gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        trail.enabled = false;
    }
}
