using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TouchInputManager : MonoBehaviour
{
    public InputActionAsset inputActions;
    public UnityEvent<Vector2> onTouch;
    public UnityEvent<Vector2> onTouchHeld;

    InputAction actionPosition;
    InputAction actionTouch;

    public bool touchActive { get; private set; }

    public Vector2 inputActionPosition
    {
        get
        {
            return actionPosition.ReadValue<Vector2>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        actionPosition = inputActions["TouchPosition"];
        actionTouch = inputActions["TouchPress"];
    }

    void OnEnable()
    {
        actionTouch.performed += TouchPerformed;
        actionTouch.canceled += TouchEnded;
    }

    void OnDisable()
    {
        actionTouch.performed -= TouchPerformed;
        actionTouch.canceled -= TouchEnded;
    }

    void Update()
    {
        if (touchActive)
        {
            onTouchHeld.Invoke(inputActionPosition);
        }
    }

    public void TouchPerformed(InputAction.CallbackContext context)
    {
        touchActive = true;
        onTouch.Invoke(inputActionPosition);
    }

    public void TouchPerformed(Vector2 position)
    {
        touchActive = true;
        onTouch.Invoke(position);
    }

    public void TouchEnded(InputAction.CallbackContext context)
    {
        TouchEnded();
    }

    public void TouchEnded()
    {
        touchActive = false;
    }
}
