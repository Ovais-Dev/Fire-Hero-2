using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text finalScoreText;
    float score;
    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        GameManager.instance.gameOverAction += SetFinalScore;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void IncrementScore(float val = 1f)
    {
        score+=val;
        string scoreStr = "";
        if (score >= 1_000_000_000)
            scoreStr = (score / 1_000_000_000).ToString("0.#") + "B";
        else if (score >= 1_000_000)
            scoreStr = (score / 1_000_000).ToString("0.#") + "M";
        else if (score >= 1_000)
            scoreStr = (score / 1_000).ToString("0.#") + "K";
        else
            scoreStr = score.ToString("0");

        scoreText.text = scoreStr.ToString();
    }
    public void SetFinalScore()
    {
        finalScoreText.text = score.ToString("0");
    }
}
