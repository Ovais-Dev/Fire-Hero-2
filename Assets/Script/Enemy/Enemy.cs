using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class ColorValue
{
    public string name;
    public float maxColorVal;
    public Color color;
}
public class Enemy : MonoBehaviour
{
    public static int enemyCount;

    [SerializeField]private float healthValue;
    [SerializeField] private TMP_Text hlthText;

    SpriteRenderer spr;
    public ColorValue[] colorValue;

    private void Awake()
    {
        spr = GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        enemyCount++;
    }
    private void OnDisable()
    {
        enemyCount--;
    }
    // Start is called before the first frame update
    void Start()
    {
        SetColor(healthValue);
        hlthText.text = healthValue.ToString();
    }

    public void SetHealth(float health)
    {
        healthValue = Mathf.FloorToInt(health);
        hlthText.text = healthValue.ToString();
        SetColor(health);
    }

    void SetColor(float getHealth)
    {
        for (int i = 0; i <colorValue.Length; i++)
        {
            if (colorValue[i].maxColorVal >= getHealth)
            {
                spr.color = colorValue[i].color;
                break;
            }
        }
    }
    public void TakeDamage(float val)
    {
        float newVal = (val < healthValue) ? val : healthValue;
        healthValue -= Mathf.FloorToInt(val);
        hlthText.text = healthValue.ToString();
        SetColor(healthValue);
        ScoreManager.instance.IncrementScore(newVal);
        if (healthValue <= 0)
        {
            gameObject.SetActive(false);
            GameObject effect = DestroyEffectPooling.instance.GetEffect();
            effect.transform.position = transform.position;
            effect.SetActive(true);
            effect.GetComponent<ParticleSystem>().Play();
        }
    }
    public void TakeAllDamage()
    {
        TakeDamage(healthValue);
    }
    public void ResetHealth()
    {
        SetHealth(50);
    }
}
