using System.Collections;
using System.Collections.Generic;
using Home;
using TMPro;
using UnityEngine;

public class BottomPopup : NxPopup<BottomPopupInfo>
{
    public static BottomPopup Instance;
    [SerializeField] TMP_Text text;
    [SerializeField] GameObject content;
    [SerializeField] int duration;

    private void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        else Instance = this;
    }

    public override void Show(BottomPopupInfo data)
    {
        Setup(data);
        Debug.Log(data.message);
        content.SetActive(true);
        Invoke(nameof(TurnOff), duration);
    }
    public override void Setup(BottomPopupInfo data)
    {
        if(data.isError)
            text.color = Color.red;
        else
            text.color = Color.green;

        text.text = data.message;
    }
    public override void TurnOff()
    {
        content.SetActive(false);
    }
}
public struct BottomPopupInfo
{
    public string message;
    public bool isError;
    public BottomPopupInfo(string message, bool isError = true)
    {
        this.message = message;
        this.isError = isError;
    }
}