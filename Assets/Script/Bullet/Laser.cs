using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [Header("Laser Property")]
    [SerializeField] float disableTime = 0.5f;


    private void OnEnable()
    {
        Invoke(nameof(DisableObj), disableTime);
    }
    void DisableObj()
    {
        gameObject.SetActive(false);
    }
    
}
