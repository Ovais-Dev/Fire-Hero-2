using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyEffectPooling : MonoBehaviour
{
    public static DestroyEffectPooling instance;

    [SerializeField] GameObject destroyEffect;

    [Header("Pooling System")]
    [SerializeField] private int totalCount;
    [SerializeField] private Transform effectHolder;
    private List<GameObject> effectList = new List<GameObject>();


    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        InitializeEffects();
    }

    public GameObject GetEffect()
    {
        foreach (var effect in effectList)
        {
            if (!effect.activeInHierarchy)
            {
                return effect;
            }
        }
        return CreateEffect();
    }

    void InitializeEffects()
    {
        for(int i = 0; i < totalCount; i++)
        {
            GameObject obj = Instantiate(destroyEffect, effectHolder);
            effectList.Add(obj);
            obj.SetActive(false);
        }
    }

    GameObject CreateEffect()
    {
        GameObject obj = Instantiate(destroyEffect, effectHolder);
        effectList.Add(obj);
        obj.SetActive(false);
        return obj;
    }
}
