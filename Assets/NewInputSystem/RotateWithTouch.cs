using UnityEngine;
using ScreenInteraction = ScreenInteractionController.ScreenInteraction;
using System.Collections.Generic;

public class RotateWithTouch : MonoBehaviour
{
    public float speed = 1f;

    public float verticalMin = -45f, verticalMax = 70f;

    private Vector2 previousTouchPosition;
    
    private float currentVerticalAngle = 0f;

    private int previousId = -1;

    private List<ScreenInteraction> interactions = new List<ScreenInteraction>();

    public void Update()
    {
        // Only process rotation if there is exactly one interaction
        if (interactions.Count == 1)
        {
            UpdateFromInteraction(interactions[0]);
        }
        interactions.Clear();
    }

    public void QueueInteraction(ScreenInteraction screenInteraction)
    {
        interactions.Add(screenInteraction);
    }

    public void UpdateFromInteraction(ScreenInteraction screenInteraction)
    {
        // If the interaction is ending, reset the previous touch position and return.
        if (!screenInteraction.isPressed)
        {
            previousTouchPosition = Vector2.zero;
            return;
        }

        // If we're swapping fingers, update the previousId and previousTouchPosition and nothing else.
        if (screenInteraction.Id != previousId)
        {
            previousId = screenInteraction.Id;
            previousTouchPosition = screenInteraction.screenPosition;
            return;
        }

        // If we make it this far, we should be able to calculate the touch delta and rotate the object accordingly.
        if (previousTouchPosition != Vector2.zero)
        {
            Vector2 touchDelta = screenInteraction.screenPosition - previousTouchPosition;
            Rotate(touchDelta);
        }

        previousTouchPosition = screenInteraction.screenPosition;
    }

    public void Rotate(Vector2 touchDelta)
    {
        float rotationX = touchDelta.x * speed;
        float rotationY = -touchDelta.y * speed;

        currentVerticalAngle = Mathf.Clamp(currentVerticalAngle + rotationY, verticalMin, verticalMax);
        transform.localEulerAngles = new Vector3(currentVerticalAngle, transform.localEulerAngles.y + rotationX, 0);
    }
}
