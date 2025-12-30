using System.Collections;
using System.Collections.Generic;
using Home;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CenterPopup : NxPopup<CenterPopupInfo>
{
    public static CenterPopup instance;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text body;
    [SerializeField] GameObject content;
    [SerializeField] TMP_Text okButtonText;
    [SerializeField] TMP_Text cancelButtonText;
    [SerializeField] Button okButton;
    [SerializeField] Button cancelButton;

    private void Awake() => instance = this;
    public override void Show(CenterPopupInfo data)
    {
        Setup(data);
        content.SetActive(true);
    }
    public override void Setup(CenterPopupInfo data)
    {
        title.text = data.title;
        body.text = data.message;
        
        if (string.IsNullOrEmpty(data.okText)) okButton.gameObject.SetActive(false);
        else okButtonText.text = data.okText;
        
        if (string.IsNullOrEmpty(data.cancelText)) cancelButton.gameObject.SetActive(false);
        else cancelButtonText.text = data.cancelText;
        
        data.onYes += TurnOff;
        okButton.onClick.RemoveAllListeners();
        okButton.onClick.AddListener(data.onYes);
        
        cancelButton.onClick.RemoveAllListeners();
        if (data.onNo != null) cancelButton.onClick.AddListener(data.onNo);
        cancelButton.onClick.AddListener(TurnOff);
    }
    public override void TurnOff()
    {
        content.SetActive(false);
    }
}
public struct CenterPopupInfo
{
    public string title;
    public string message;
    public string okText;
    public string cancelText;
    public UnityAction onYes;
    public UnityAction onNo;
    public CenterPopupInfo(string title, string message, UnityAction onYes, UnityAction onNo = null, string okText = "Yes", string cancelText = "No")
    {
        this.title = title;
        this.message = message;
        this.onYes = onYes;
        if (onNo != null) this.onNo = onNo;
        else this.onNo = null;
        this.okText = okText;
        this.cancelText = cancelText;
    }
}
