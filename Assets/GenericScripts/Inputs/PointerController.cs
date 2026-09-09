using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class PointerController : MonoBehaviour
{
    public struct Pointer
    {
        public Pointer(Vector2 screenPosition, bool isPressed)
        {
            this.screenPosition = screenPosition;
            this.isPressed = isPressed;
        }

        public Vector2 screenPosition;
        public bool isPressed;

        public Vector3 GetWorldPosition(Camera camera)
        {
            return camera.ScreenToWorldPoint(screenPosition);
        }
    }

    /// <summary>
    /// Signals a new pointer every frame during which contact is made with the screen.
    /// </summary>
    public UnityEvent<Pointer> onPointerUpdate;

    /// <summary>
    /// Signals when the pointer begins or ends.
    /// </summary>
    public UnityEvent<bool> onPointerPress;

    /// <summary>
    /// Signals when the pointer changes position (screen space).
    /// </summary>
    public UnityEvent<Vector2> onPointerPosition;

    private Vector2 screenPosition;
    private bool isPressed;
    private bool isPointerActive;

    void Start()
    {
        // Turns on enhanced touches, simplifying multi-touch reading 
        EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (isPointerActive)
        {
            var pointer = new Pointer(screenPosition, isPressed);
            onPointerUpdate.Invoke(pointer);
        }
        #if UNITY_EDITOR
        else
        {
            var interactions = ScreenInteractionController.GetLegacyInteractions();
            if (interactions.Length > 0)
            {
                var pointer = new Pointer(interactions[0].screenPosition, true);
                onPointerUpdate.Invoke(pointer);
            }
        }
        #endif
    }

    void LateUpdate()
    {
        isPointerActive = isPressed;
    }

    public void OnPress(InputAction.CallbackContext context)
    {
        isPointerActive = true;
        isPressed = context.performed;
        onPointerPress.Invoke(isPressed);
    }

    public void OnPosition(InputAction.CallbackContext context)
    {
        screenPosition = context.ReadValue<Vector2>();
        onPointerPosition.Invoke(screenPosition);
    }
}
