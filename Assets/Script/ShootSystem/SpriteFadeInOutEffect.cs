using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class SpriteFadeInOutEffect : MonoBehaviour
{
    public event Action fadeStart;
    public event Action fadeEnd;

    [Header("FadeInOutEffect")]
    [SerializeField] private SpriteRenderer render;
    [SerializeField] private float fadeInOutDuration = 1.5f;
    [SerializeField] private float fadeInOutRate = 4f;
    [SerializeField] private Color fadeOutColor;

    Color initialColor;
    
    private void Start()
    {
        initialColor = render.color;
    }

    IEnumerator FadingLoopCoroutine()
    {
        fadeStart?.Invoke();
        int fadeCount = (int)(fadeInOutDuration*fadeInOutRate);
        while (fadeCount>0)
        {
            yield return new WaitForSeconds(1f / fadeInOutRate);
            ColorChange();
            fadeCount--;
        }
        ChangeToInitial();
    }
    public void StartFade() => StartCoroutine(FadingLoopCoroutine());
    void ColorChange()
    {
        render.color = (render.color == initialColor) ? fadeOutColor : initialColor;
    }
    void ChangeToInitial()
    {
        fadeEnd?.Invoke();
        render.color = initialColor;
    }
}
