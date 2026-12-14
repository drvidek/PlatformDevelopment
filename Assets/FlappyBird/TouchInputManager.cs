using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TouchInputManager : MonoBehaviour
{
    public InputActionAsset inputActions;

    public UnityEvent<Vector2> onTouch;
    public UnityEvent<Vector2> onTouchHeld;

    InputAction actionPosition;
    InputAction actionPress;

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
        inputActions.Enable();
        actionPosition = inputActions["TouchPosition"];
        actionPress = inputActions["TouchPress"];
    }

    void OnEnable()
    {
        actionPress.performed += TouchPerformed;
        actionPress.canceled += TouchEnded;
    }

    void OnDisable()
    {
        actionPress.performed -= TouchPerformed;
        actionPress.canceled -= TouchEnded;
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

    public void TouchEnded(InputAction.CallbackContext context)
    {
        touchActive = false;
    }
}
