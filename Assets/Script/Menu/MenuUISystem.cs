using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuUISystem : MonoBehaviour
{
    bool escaping = false;
    [SerializeField] private float exitTime = 1f;
    float currentExitTime = 0f;

    private void Start()
    {
        currentExitTime = exitTime;
    }

    public void ChangeScene(string sceneName)=>SceneManager.LoadScene(sceneName);

    private void Update()
    {
        if (escaping && currentExitTime > 0f)
        {
            currentExitTime -= Time.deltaTime;
            if (currentExitTime <= 0f)
            {
                escaping = false;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Exit();
                Debug.Log("Exiting Application");
            }
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!escaping)
            {
                escaping = true;
                currentExitTime = exitTime;
            }
        }
       
       
        
    }


    public void Exit() => Application.Quit();
}
