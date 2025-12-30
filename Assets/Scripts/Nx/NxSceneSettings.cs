using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace Home
{
    public class NxSceneSettings : MonoBehaviour
    {
        [SerializeField] private ScreenOrientation orientation;
        [SerializeField] private int targetFrameRate = 60;
        [SerializeField] private UnityEvent startEvents;

        private void Start()
        {
            Screen.orientation = orientation;
            Application.targetFrameRate = targetFrameRate; 
            startEvents?.Invoke();
        }
    }
}