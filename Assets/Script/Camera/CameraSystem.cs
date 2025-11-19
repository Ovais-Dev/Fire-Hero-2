using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSystem : MonoBehaviour
{

    public Transform target;

    public float camOrthoSize;
    Camera cam;

    float newSize;
    float time;
    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
        //cam.orthographicSize = Mathf.Lerp(cam.orthographicSize,newSize,)
    }
    IEnumerator CameraLerp()
    {
        float elapsedTime = 0;
        while (elapsedTime < time)
        {
            yield return new WaitForSeconds(0.01f);
            elapsedTime += Time.deltaTime;
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, newSize, elapsedTime);
        }
        yield return null;
    }
}
