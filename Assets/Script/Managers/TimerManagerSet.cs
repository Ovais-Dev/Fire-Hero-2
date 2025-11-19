using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TimerManagerSet : MonoBehaviour
{
    public static TimerManagerSet instance;

    public Slider progressSlider;

    float timer;

    [SerializeField] private Image[] locator;
   [SerializeField] private int[] ratios;
    [SerializeField] private float[] pos;

    int crossedIndex = 0;
    private void Awake()
    {
        instance = this;
        
    }
    // Start is called before the first frame update
    void Start()
    {
        progressSlider.maxValue = timer;
        progressSlider.value = 0;
        GetRatios();
        //locator[0].rectTransform.rect = new Vector2()
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.gameState == GameState.Over) return;
        if (crossedIndex >= locator.Length) return;
        progressSlider.value += Time.deltaTime;
        if (progressSlider.value >= pos[crossedIndex])
        { 
            locator[crossedIndex].enabled = false;
            crossedIndex++;
            ReachedPosition();
        }
    }

    void ReachedPosition()
    {
        Time.timeScale = 0;
        GameManager.instance.ActivateAction();
    }

    public void SetTimer(float timer)
    {
        this.timer = timer;
    }
    void GetRatios()
    {
        ratios = new int[locator.Length];
        pos = new float[locator.Length];
        int allRatio = 0;
        for (int i=0; i < ratios.Length; i++)
        {
            ratios[i] = Random.Range(3, 5);
            allRatio += ratios[i];
        }
        int addRatio = 0;
        const float xVal = 956;
        for(int i = 0; i < ratios.Length; i++)
        {
            addRatio += ratios[i];
            pos[i] = addRatio * timer / allRatio;

            locator[i].GetComponent<RectTransform>().anchoredPosition = Vector2.right * (addRatio * xVal / allRatio);
        }
    }
}
