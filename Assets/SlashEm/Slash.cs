using UnityEngine;
using System;
using Pointer = Multi.PointerController.Pointer;

public class Slash : MonoBehaviour
{
    public const float pollingFrequency = 0.1f;

    public int touchID;

    public TrailRenderer trail;

    public Gradient gradient;

    [Tooltip("How many world units a slice must travel in one frame to be considered full power")]
    public float powerFactor = 1f;

    public Action onDestroy;

    private Vector2 _delta;

    public Vector2 delta
    {
        get
        {
            return _delta;
        }
        private set
        {
            _delta = value;
            deltaDistance = _delta.magnitude;
        }
    }

    public float deltaDistance { get; private set; }

    public void Initialise(Pointer pointer)
    {
        touchID = pointer.touchID;
        UpdateFromPointer(pointer);
    }

    public void UpdateFromPointer(Pointer pointer)
    {
        if (!pointer.isPressed)
        {
            trail.autodestruct = true;
            return;
        }
        Vector3 newPosition = pointer.GetWorldPosition(SlashController.mainCamera);
        delta = newPosition - transform.position;
        transform.position = newPosition;
        SetColor();
    }

    public void OnDestroy()
    {
        onDestroy?.Invoke();
    }

    public void SetColor()
    {
        if (Time.time % pollingFrequency > Time.deltaTime)
            return;

        print("setting color with" + deltaDistance);
        var grad = new Gradient();
        var col = gradient.Evaluate(deltaDistance / powerFactor);
        grad.SetKeys(new GradientColorKey[] { new(col, 0) }, new GradientAlphaKey[] { new(1, 0) });
        trail.colorGradient = grad;
    }
}
