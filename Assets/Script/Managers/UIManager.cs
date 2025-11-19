using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameWinPanel;

    [SerializeField] private Button pauseButton;
    [SerializeField] private Button pauseExitButton;

    public event Action pauseAction;
    public event Action unPauseAction;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        gameWinPanel.SetActive(false);
        pauseAction += () => { pausePanel.SetActive(true);Time.timeScale = 0;GameManager.instance.gameState = GameState.Pause; };
        unPauseAction += () => { pausePanel.SetActive(false); Time.timeScale = 1f; GameManager.instance.gameState = GameState.Play; };

        pauseButton.onClick.AddListener(()=>pauseAction());
        pauseExitButton.onClick.AddListener(() => unPauseAction());

        GameManager.instance.powerAction += () => pauseButton.interactable = false;
        GameManager.instance.gameOverAction += () => gameOverPanel.SetActive(true);
    }

    public void ActivatingPauseButton()
    {
        pauseButton.interactable = true;
    }
    public void Restart()
    {
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
        GameManager.instance.gameState = GameState.Play;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SceneChange(string sceneName) => SceneManager.LoadScene(sceneName);
    
    public void GameWins()
    {
        GameManager.instance.gameOverAction -= () => gameOverPanel.SetActive(true);
        GameManager.instance.gameOverAction += () => gameWinPanel.SetActive(true);
    }
}
