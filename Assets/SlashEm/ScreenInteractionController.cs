using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class ScreenInteractionController : MonoBehaviour
{
    public struct ScreenInteraction
    {
        /// <summary>
        /// Initializes a new instance of the ScreenInteraction struct using the specified screen position, press state, and ID.
        /// </summary>
        /// <param name="screenPosition"></param>
        /// <param name="isPressed"></param>
        /// <param name="touchId"></param>
        public ScreenInteraction(Vector2 screenPosition, bool isPressed, int Id)
        {
            this.screenPosition = screenPosition;
            this.isPressed = isPressed;
            this.Id = Id;
        }

        /// <summary>
        /// Initializes a new instance of the ScreenInteraction struct using an EnhancedTouch.Touch.
        /// </summary>
        /// <param name="touch"></param>
        public ScreenInteraction(Touch touch)
        {
            screenPosition = touch.screenPosition;
            isPressed = touch.inProgress;
            Id = touch.touchId;
        }

        /// <summary>
        /// Initializes a new instance of the ScreenInteraction struct using a UnityEngine.Touch.
        /// </summary>
        /// <param name="touch"></param>
        public ScreenInteraction(UnityEngine.Touch touch)
        {
            screenPosition = touch.position;
            isPressed = touch.phase != UnityEngine.TouchPhase.Ended && touch.phase != UnityEngine.TouchPhase.Canceled;
            Id = touch.fingerId;
        }

        public int Id;
        public Vector2 screenPosition;
        public bool isPressed;

        public Vector3 GetWorldPosition(Camera camera, bool useZ = false)
        {
            var worldPosition = camera.ScreenToWorldPoint(screenPosition);
            if (!useZ)
            {
                worldPosition.z = 0f;
            }
            return worldPosition;
        }
    }

    public InputActionAsset inputActions;

    [Range(1, 10)]
    public int touchesAllowed = 1;

    /// <summary>
    /// Signals a new interaction every frame during which contact is made with the screen.
    /// </summary>
    public UnityEvent<ScreenInteraction> onInteraction;

    void Start()
    {
        EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (Touch.activeTouches.Count > 0)
        {
            int i = 0;
            foreach (var touch in Touch.activeTouches)
            {
                // Use each touch as the basis for a ScreenInteraction
                onInteraction.Invoke(new ScreenInteraction(touch));

                // Increment the touch counter and break if we've reached the allowed limit
                if (++i >= touchesAllowed)
                {
                    break;
                }
            }

            // If there are active touches, we don't want to check other inputs
            return;
        }

        var action = inputActions["TouchPress"];

        // We check for released so we know when a simulated touch ends
        if (action.IsPressed() || action.WasReleasedThisFrame())
        {
            // Manually construct a ScreenInteraction from the input actions
            onInteraction.Invoke(new ScreenInteraction(inputActions["TouchPosition"].ReadValue<Vector2>(), action.IsPressed(), 0));

            // Like before, we should return here early to avoid processing other input methods
            return;
        }

        // We don't want to use the old input manager at all,
        // unless we're in the Unity Editor for testing purposes
#if UNITY_EDITOR
        // If we're getting inputs from the Unity Editor (mouse or touch simulation)
        foreach (var interaction in GetLegacyInteractions())
        {
            onInteraction.Invoke(interaction);
        }
#endif
    }

    public static ScreenInteraction[] GetLegacyInteractions()
    {
        if (Input.touchCount > 0)
        {
            ScreenInteraction[] interactions = new ScreenInteraction[Input.touchCount];
            // Loop through all touches allowed and invoke the onTouch event for each one
            for (int i = 0; i < Input.touchCount; i++)
            {
                UnityEngine.Touch touch = Input.GetTouch(i);
                interactions[i] = new ScreenInteraction(touch);
            }

            // Since touches count as mouse inputs, we need to stop early here
            return interactions;
        }

        // Fallback to the mouse if touch fails
        if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
        {
            // 'isPressed' here is based on whether the mouse button is held down
            var interaction = new ScreenInteraction(Input.mousePosition, Input.GetMouseButton(0), 0);
            return new ScreenInteraction[] { interaction };
        }

        // Returning an empty array is safer than returning null
        return new ScreenInteraction[0];
    }
}