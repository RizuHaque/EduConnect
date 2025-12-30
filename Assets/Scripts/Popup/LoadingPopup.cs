using System;
using System.Collections;
using System.Collections.Generic;
using Home;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingPopup : NxPopup<Action<Action>>
{
    public static LoadingPopup instance;
    [SerializeField] GameObject content;

    private void Awake() => instance = this;
    public override void Show(Action<Action> data)
    {
        content.SetActive(true);
        Setup(data);
    }
    public override void Setup(Action<Action> data)
    {
        data(TurnOff);
    }
    public override void TurnOff()
    {
        content.SetActive(false);
    }
}