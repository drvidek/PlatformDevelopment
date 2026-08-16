using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TouchController : MonoBehaviour
{
    /// <summary>
    /// Signals a new pointer every frame during which contact is made with the screen.
    /// </summary>
    public UnityEvent<Touch> onPointerUpdate;

    public bool isAnyPointerActive
    {
        get => Touch.activeTouches.Count > 0;
    }

    void Start()
    {
        EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (isAnyPointerActive)
        {
            foreach (var touch in Touch.activeTouches)
            {
                onPointerUpdate.Invoke(touch);
            }
        }
    }
}