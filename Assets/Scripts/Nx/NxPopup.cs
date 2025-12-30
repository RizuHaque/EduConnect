using Sirenix.OdinInspector;
using UnityEngine;

namespace Home
{
    public abstract class NxPopup<T>: MonoBehaviour
    {
        [ShowInInspector, ReadOnly] public T EntryData { get; set; }
        public abstract void Show(T data);//always setup before enabling component
        public abstract void Setup(T data);//always set the entry data here
        public abstract void TurnOff();
    }
}