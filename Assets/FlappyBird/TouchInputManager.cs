using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TouchInputManager : MonoBehaviour
{
    public InputActionAsset inputActions;

    public UnityEvent<Vector2> onTouch;

    InputAction actionPosition;
    InputAction actionPress;

    public bool touchActive { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        actionPosition = inputActions["TouchPosition"];
        actionPress = inputActions["TouchPress"];
    }

    void OnEnable()
    {
        inputActions.Enable();
        actionPress.performed += TouchPerformed;
    }

    void OnDisable()
    {
        inputActions.Disable();
        actionPress.performed -= TouchPerformed;
    }

    public void TouchPerformed(InputAction.CallbackContext context)
    {
        touchActive = true;
        onTouch.Invoke(actionPosition.ReadValue<Vector2>());
    }
}
