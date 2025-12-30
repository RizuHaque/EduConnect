using DanielLochner.Assets.SimpleScrollSnap;
using UnityEngine;

namespace Home
{
    public class NxTabSelector_ScrollSnap : MonoBehaviour, INxSelector
    {
        [SerializeField] private SimpleScrollSnap scrollSnap;
        public void Select(int id)
        {
            scrollSnap.GoToPanel(id);
        }
    }
}