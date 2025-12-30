using System.Collections;
using System.Collections.Generic;
using Home;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NxTabButton : MonoBehaviour, IPointerDownHandler, INxSelectable
{
    [HideIf("buttonType", ButtonType.ObjectSwap)]
    [SerializeField] private Image icon;
    
    [ShowIf("buttonType", ButtonType.SpriteSwap)]
    [SerializeField] private Sprite defaultSprite;
    [ShowIf("buttonType", ButtonType.SpriteSwap)]
    [SerializeField] private Sprite selectedSprite;
    
    [ShowIf("buttonType", ButtonType.ObjectSwap)]
    [SerializeField] private GameObject defaultObject;
    [ShowIf("buttonType", ButtonType.ObjectSwap)]
    [SerializeField] private GameObject selectedObject;
    
    [Required] [SerializeField] private NxTabGroup nxTabGroup;
    [Required] [SerializeField] private int tabIndex;
    [Required] [SerializeField] private ButtonType buttonType = ButtonType.SpriteSwap;
    private void Start()
    {
        nxTabGroup.Subscribe(this);
    }

    public void Select()
    {
        switch (buttonType)
        {
            case ButtonType.SpriteSwap:
                if (selectedSprite != null && icon != null) icon.sprite = selectedSprite;
                break;
            case ButtonType.ColorDimmer:
                if (icon != null) icon.color = new Color(icon.color.r, icon.color.g, icon.color.b, 1f);
                break;
            case ButtonType.ObjectSwap:
                defaultObject.SetActive(false);
                selectedObject.SetActive(true);
                break;
        }
        
    }
    public void Deselect()
    {
        switch (buttonType)
        {
            case ButtonType.SpriteSwap:
                if (defaultSprite != null && icon != null) icon.sprite = defaultSprite;
                break;
            case ButtonType.ColorDimmer:
                if (icon != null) icon.color = new Color(icon.color.r, icon.color.g, icon.color.b, 0.3f);
                break;
            case ButtonType.ObjectSwap:
                defaultObject.SetActive(true);
                selectedObject.SetActive(false);
                break;
        }
        
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        nxTabGroup.OnTabSelected(this, tabIndex);
    }
    public enum ButtonType
    {
        SpriteSwap,
        ColorDimmer,
        ObjectSwap
    }
}
