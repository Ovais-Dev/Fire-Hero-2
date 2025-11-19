using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMovement : MonoBehaviour
{
    public float moveSpeed = 2f;

    public Vector2 movePos; // pos to reach


    public float certainYHeight;
    public float yVariation = 2f;
    public float xVariation = 2f;

    public float delayTime = 0.3f;
    float countTimer;
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, movePos, moveSpeed*Time.deltaTime);
        if (Vector2.Distance(transform.position, movePos) < 0.1f)
        {
            if (countTimer <= 0)
            {
                ChangeMovePos();
                countTimer = delayTime;
            }
            else
            {
                countTimer -= Time.deltaTime;
            }
        }
    }
    void ChangeMovePos()
    {
        float x = Random.Range(-xVariation, xVariation);
        float y = Random.Range(-yVariation, yVariation) + certainYHeight;
        movePos = new Vector2(x, y);
    }

}
