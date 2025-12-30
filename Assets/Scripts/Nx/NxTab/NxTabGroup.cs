using System.Collections.Generic;
using UnityEngine;

namespace Home
{
    [RequireComponent(typeof(INxSelector))]
    public class NxTabGroup : MonoBehaviour
    {
        List<INxSelectable> tabButtons;
        public void Subscribe(INxSelectable nxSelectable)
        {
            if (tabButtons == null) tabButtons = new List<INxSelectable>();
            tabButtons.Add(nxSelectable);
        }
        public void OnTabSelected(INxSelectable nxSelectable, int id)
        {
            ResetTabs();
            nxSelectable.Select();
            if (GetComponent<INxSelector>() != null)
            {
                var components = GetComponents<INxSelector>();
                foreach (var component in components)
                {
                    component.Select(id);
                }
            }
        }
        public void ResetTabs()
        {
            foreach (var selectable in tabButtons)
            {
                selectable.Deselect();
            }
        }
    }
}