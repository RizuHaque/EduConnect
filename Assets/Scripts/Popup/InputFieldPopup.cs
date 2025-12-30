using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Home;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputFieldPopup : NxPopup<InputFieldPopupInfo>
{
    public static InputFieldPopup instance;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text desc;
    [SerializeField] TMP_InputField[] inputFields;
    [SerializeField] GameObject content;
    [SerializeField] TMP_Text okButtonText;
    [SerializeField] TMP_Text cancelButtonText;
    [SerializeField] Button okButton;
    [SerializeField] Button cancelButton;

    private void Awake() => instance = this;
    public override void Show(InputFieldPopupInfo data)
    {
        Setup(data);
        content.SetActive(true);
    }
    public override void Setup(InputFieldPopupInfo data)
    {
        title.text = data.title;
        if(desc) desc.text = data.desc;
        else desc.text = "";
        
        for (int i = 0; i < data.inputFieldTexts.Length; i++)
        {
            inputFields[i].placeholder.GetComponent<TMP_Text>().text = data.inputFieldTexts[i];
            inputFields[i].gameObject.SetActive(true);
        }
        
        if (string.IsNullOrEmpty(data.okText)) okButton.gameObject.SetActive(false);
        else okButtonText.text = data.okText;
        
        if (string.IsNullOrEmpty(data.cancelText)) cancelButton.gameObject.SetActive(false);
        else cancelButtonText.text = data.cancelText;
        
        data.onYes += (data) =>
        {
            TurnOff();
        };
        okButton.onClick.RemoveAllListeners();
        okButton.onClick.AddListener(()=>
        {
            data.onYes.Invoke(inputFields.Select(inputField => inputField.text).ToArray());
        });
        
        cancelButton.onClick.RemoveAllListeners();
        if (data.onNo != null) cancelButton.onClick.AddListener(data.onNo);
        cancelButton.onClick.AddListener(TurnOff);
    }

    public override void TurnOff()
    {
        content.SetActive(false);
    }
}
public struct InputFieldPopupInfo
{
    public string title;
    public string[] inputFieldTexts;
    public string okText;
    public string cancelText;
    public string desc;
    public UnityAction<string[]> onYes;
    public UnityAction onNo;
    public InputFieldPopupInfo(string title, string[] inputFieldTexts, UnityAction<string[]> onYes, UnityAction onNo = null, string okText = "Yes", string cancelText = "No", string desc = null)
    {
        this.title = title;
        this.inputFieldTexts = inputFieldTexts;
        this.onYes = onYes;
        if (onNo != null) this.onNo = onNo;
        else this.onNo = null;
        this.okText = okText;
        this.cancelText = cancelText;
        this.desc = desc;
    }
}
