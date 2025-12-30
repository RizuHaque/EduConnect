using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home
{
    //TODO: Custom button type functionality for NxEntry
    [RequireComponent(typeof(Button))]
    public abstract class NxEntry<T> : MonoBehaviour
    {
        public T EntryData { get; set; }
        public abstract void Setup(T data, NxPopup<T> popupPanel);
    }
}