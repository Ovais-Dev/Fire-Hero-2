using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
using System.Linq;
using UnityEngine.UI;

[System.Serializable]
class Powers
{
    public string powerName;
    public Action action;
    public Powers(string name,Action action)
    {
        powerName = name;
        this.action = action;
    }
}

public class PowerManager : MonoBehaviour
{
    public static PowerManager instance;

    [SerializeField] PowerButton[] powerButtons;

    [SerializeField] private GameObject powerPanel;

    private List<Powers> powers;

    Button[] buttonUI;
    //List<UnityEvent> getUnityEvents;

    // action set
    
    SpaceShipPowerManager spaceShipManager;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        spaceShipManager = FindObjectOfType<SpaceShipPowerManager>();
        //bulletShooter = FindObjectOfType<BulletShooter>();
        buttonUI = powerButtons.Select(p => p.GetComponent<Button>()).ToArray();
        AddPowerUpsData();
        powerPanel.SetActive(false);
        GameManager.instance.powerAction += () => { powerPanel.SetActive(true); SelectRandomPowers(); };
    }
    void AddPowerUpsData()
    {
        powers = new List<Powers>
        {
            new Powers("front", ()=>spaceShipManager.Front()),
            new Powers("side", ()=>spaceShipManager.Side()),
            new Powers("laser", ()=>spaceShipManager.Laser()),
            new Powers("allies", ()=>spaceShipManager.MiniShooter()),
            new Powers("rate", ()=> spaceShipManager.RateIncrease()),
            new Powers("booster",()=>spaceShipManager.DamageIncrease()),
            //new Powers("bounce", ()=> Debug.Log("Side Bounce Starts")),
            new Powers("shield", ()=>spaceShipManager.Shield()),
        };
    }
    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.U))
        //{
        //    SelectRandomPowers();
        //}
    }
    public void SelectRandomPowers()
    {
        var chosenPowers = powers
            .OrderBy(x => UnityEngine.Random.value)
            .Take(powerButtons.Length)
            .ToList();

        for (int i = 0; i < powerButtons.Length; i++)
        {
            var newPower = chosenPowers[i];
            powerButtons[i].SetUI(newPower.powerName);
            buttonUI[i].onClick.RemoveAllListeners();
            buttonUI[i].onClick.AddListener(() => { newPower.action();powerPanel.SetActive(false);Time.timeScale = 1;UIManager.instance.ActivatingPauseButton(); });
        }
    }

}
