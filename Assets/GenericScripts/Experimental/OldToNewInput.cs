using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Bridges legacy Input Manager touches into the new Input System's Touchscreen device.

/////////// DO NOT USE IN CLASSES OR DEVELOPMENT OF MATERIALS ///////////

// Not fully functional - touches cancel early after brief movement and fail to register correctly.
// Old Touch input is correctly read from the legacy Input Manager,
// but the new Input System's Touchscreen device does not reflect them accurately.
// Unclear where the issue lies.
public class OldToNewInput : MonoBehaviour
{
    // Own our device instead of writing to Touchscreen.current, which the Editor's
    // "Simulated Touchscreen" (from EnhancedTouchSupport/mouse simulation) can steal at any time.
    private Touchscreen touchscreen;

    void OnEnable()
    {
        touchscreen = InputSystem.AddDevice<Touchscreen>("BridgedTouchscreen");
    }

    void OnDisable()
    {
        if (touchscreen != null)
        {
            InputSystem.RemoveDevice(touchscreen);
            touchscreen = null;
        }
    }

    void Update()
    {
        if (touchscreen == null)
        {
            return;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            int touchId = touch.fingerId;
            print($"Touch ID: {touchId}, Position: {touch.position}, Phase: {touch.phase}");

            var state = new TouchState
            {
                touchId = touchId,
                position = touch.position,
                delta = touch.deltaPosition,
                phase = ToNewPhase(touch.phase),
                tapCount = (byte)touch.tapCount
            };

            InputSystem.QueueStateEvent(touchscreen, state);
        }
    }

    private static UnityEngine.InputSystem.TouchPhase ToNewPhase(UnityEngine.TouchPhase phase)
    {
        switch (phase)
        {
            case UnityEngine.TouchPhase.Began: return UnityEngine.InputSystem.TouchPhase.Began;
            case UnityEngine.TouchPhase.Moved: return UnityEngine.InputSystem.TouchPhase.Moved;
            case UnityEngine.TouchPhase.Stationary: return UnityEngine.InputSystem.TouchPhase.Stationary;
            case UnityEngine.TouchPhase.Ended: return UnityEngine.InputSystem.TouchPhase.Ended;
            case UnityEngine.TouchPhase.Canceled: return UnityEngine.InputSystem.TouchPhase.Canceled;
            default: return UnityEngine.InputSystem.TouchPhase.None;
        }
    }
}
