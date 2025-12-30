using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Events;

namespace Home
{
    public class NxTabSelector_Event : MonoBehaviour, INxSelector
    {
        [SerializeField] private UnityEvent<int> onSelect;

        public void Select(int id)
        {
            onSelect?.Invoke(id);
        }
    }
}