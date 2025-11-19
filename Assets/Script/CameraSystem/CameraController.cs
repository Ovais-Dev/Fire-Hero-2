using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController instance;

    Camera cam;

    [Header("Camera Scalinig Properties")]
    public float scalingSpeed;
    bool scaling = false;
    float elapsedTime;

    float initialOrthoSize;
    float finalSize;

    private void Awake()
    {

        instance = this;
    }
    private void Start()
    {
        cam = Camera.main;
        initialOrthoSize = cam.orthographicSize;
        finalSize = cam.orthographicSize;
    }

   
    public float GetHalfScreenWidth()
    {
        float height = Screen.height;
        float width = Screen.width;

        float camOrtho = finalSize;

        return camOrtho * width / height;
    }
    private void Update()
    {
        if (scaling)
        {
            elapsedTime += Time.deltaTime * scalingSpeed;
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, finalSize, elapsedTime);
            if (Mathf.Abs(cam.orthographicSize - finalSize) <= 0)
            {
                scaling = false;
            }
        }
    }
    public void SetSize(float percentage)
    {
        scaling = true;
        elapsedTime = 0f;
        finalSize += percentage * 0.01f * finalSize;
    }
    public void SetInitialScale()
    {
        scaling = true;
        elapsedTime = 0f;
        finalSize = initialOrthoSize;
    }
}
