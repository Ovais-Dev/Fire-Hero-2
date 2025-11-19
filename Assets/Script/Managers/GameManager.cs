using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public enum GameState { Play, Pause, Over};
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // or
    //public delegate void PowerAction();
    //public event PowerAction powerAction;

    //or
    public event Action powerAction;
    public event Action gameOverAction;

    public GameState gameState = GameState.Play;

    public bool lastWave = false;

    private void Awake()
    {
        instance = this;
        //powerAction += () => Time.timeScale = 1;
    }
    
    public void ActivateAction()
    {
        powerAction?.Invoke();
    }

    public void GameOverAction()
    {
        gameOverAction?.Invoke();
    }
    // Start is called before the first frame update
    void Start()
    {
        gameOverAction += () => { Time.timeScale = 0f; gameState = GameState.Over; };
        Time.timeScale = 1f;
        gameState = GameState.Play;
    }

   
    void Update()
    {
        if (gameState != GameState.Play) return;
        if (!lastWave) return;
        if (Enemy.enemyCount > 0) return;
        UIManager.instance.GameWins();
        Invoke(nameof(GameOverAction), 0.5f) ;
        //gameState = GameState.Over;
    }
}
