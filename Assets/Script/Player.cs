using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteFadeInOutEffect))]
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;

    [SerializeField]private float xClampPos;
    [SerializeField] private float xClampPosOffset = -0.55f;
    float horizontal;

    private void Start()
    {
        GetComponentInChildren<SpriteFadeInOutEffect>().fadeStart += () => GetComponent<CircleCollider2D>().enabled = false;
        GetComponentInChildren<SpriteFadeInOutEffect>().fadeEnd += () => GetComponent<CircleCollider2D>().enabled = true;
        SetXClampPos();
    }

    public void SetXClampPos()
    {
        xClampPos = CameraController.instance.GetHalfScreenWidth() + xClampPosOffset;
    }

    private void Update()
    {
       
        //horizontal = Input.GetAxis("Horizontal");
        //transform.Translate(Vector2.right * horizontal * moveSpeed * Time.fixedDeltaTime);
        //transform.position = new Vector2(Mathf.Clamp(transform.position.x, -xMaxPos, xMaxPos), transform.position.y);
        //if (Application.platform == RuntimePlatform.Android)
        //{
            if (Input.touchCount > 0)
            {
                Touch newTouch = Input.GetTouch(0);
                if (EventSystem.current.IsPointerOverGameObject(newTouch.fingerId)) return;
                Vector2 touchPos = Camera.main.ScreenToWorldPoint(newTouch.position);
                transform.position = Vector3.MoveTowards(transform.position, new Vector2(touchPos.x, transform.position.y), moveSpeed * 3 * Time.deltaTime);
                transform.position = new Vector2(Mathf.Clamp(transform.position.x, -xClampPos, xClampPos), transform.position.y);
            }
           // return;
        //}
        horizontal = Input.GetAxis("Horizontal");
        if (horizontal != 0)
        {
            transform.Translate(Vector2.right * horizontal * moveSpeed * Time.deltaTime);
            transform.position = new Vector2(Mathf.Clamp(transform.position.x, -xClampPos, xClampPos), transform.position.y);
        }

    }
    private void FixedUpdate()
    {
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            GameManager.instance.GameOverAction();
        }
    }
}
