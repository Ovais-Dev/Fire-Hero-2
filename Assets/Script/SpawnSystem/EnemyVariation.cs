using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVariation : MonoBehaviour
{
    // range -2.2 to 2.2

    // to make variation, is like chose random value from -2.2 to 2.2
    // for this use random value like from 0 to 2, check and then use range 
    // same do with y pos too
    // make a grid layout,
    // use double loop for spawning.
    // use pooling object
    // make enemies and change the health

    int xRange = 0; // -2 to -2
    bool symmetry = false; // random true and false
    int yRange = 0; // -1 to 1

    public Vector2 offsets;
    //public List<GameObject> enemies = new List<GameObject>();

    private void Start()
    {
        //Rearrange();
        //foreach (GameObject enemy in enemies)
        //{
        //    enemy.SetActive(false);
        //}
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Rearrange();
        }
    }
    void Rearrange()
    {

        xRange = Random.Range(-2, 3);
        symmetry = (Random.Range(0, 2) == 1) ? true : false;
        yRange = Random.Range(-1, 2);
        List<float> xCoordinates = new List<float>();
        List<float> yCoordinates = new List<float>();
        Debug.Log(symmetry);
        Debug.Log(xRange + " " + yRange);

        symmetry = true;

        if (symmetry)
        {
            xRange = Mathf.Abs(xRange) * 2;
            for(int i = 0; i <= xRange; i++)
            {
                float xPos = (i - (xRange / 2)) * 1.1f;
                xCoordinates.Add(xPos);
                
            }

            yRange = Mathf.Abs(yRange) * 2;

            for(int i = 0; i <= yRange; i++)
            {
                float yPos = (i - (yRange / 2)) * 1.1f;
                yCoordinates.Add(yPos);
            }
        }

        int count = 0;
        for(int i = 0; i < yCoordinates.Count; i++)
        {
            for (int j = 0; j < xCoordinates.Count; j++)
            {
                GameObject enem = EndlessSpawner.instance.GetEnemy();
                enem.transform.position = new Vector2(xCoordinates[j]+offsets.x, yCoordinates[i]+offsets.y);
                enem.GetComponent<Enemy>().ResetHealth();
                enem.SetActive(true);
                count++;
            }
        }

    }

}
