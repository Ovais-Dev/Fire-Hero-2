using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
[System.Serializable]
public class ChooseColor
{
    public string name;
    public Color color;
}
[System.Serializable]
public class PowerSprite
{
    public string name;
    public Sprite powSprite;
}
[System.Serializable]
public class PowerSystem
{
    public List<ChooseColor> colorUi;
    public List<PowerSprite> powerSprite;
}

public class PowerButton : MonoBehaviour
{
    public PowerSystem powerSystem;

    public Image bgImage;
    public Image powImage;

    //public event Action clickAction;

    void SetUIColor(string colStr)
    {
        foreach (var color in powerSystem.colorUi)
        {
            if (colStr == color.name)
            {
                bgImage.color = color.color;
            }
        }

    }
    void SetUIPower(string powStr)
    {
        foreach (var powSprite in powerSystem.powerSprite)
        {
            if (powStr == powSprite.name)
            {
                powImage.sprite = powSprite.powSprite;
            }
        }
    }

    public void SetUI(string powSprite)
    {
        string colName = "";
        switch (powSprite)
        {
            case "front":
            case "side":
            case "laser":
            case "allies":
                colName = "green";
                break;
            case "shield":
            case "rate":
                colName = "blue";
                break;
            case "booster":
                colName = "red";
                break;
        }
        SetUIColor(colName);
        SetUIPower(powSprite);
    }

    //public void ClickEvent()
    //{
    //    clickAction?.Invoke();
    //}
    //public void ClearEvent()
    //{
    //    clickAction = null;
    //}
}
