using UnityEngine;
using System;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class Slash : MonoBehaviour
{

    public TrailRenderer trail;

    public float minWorldDistance = 0.2f;

    public float worldRadius = .1f;

    public LayerMask hitMask;

    public Action onDestroy;
    
    private int touchID;

    public bool isActive {get; private set; }

    // Used to calculate a valid slash distance
    private Vector3 previousPosition;

    public void Initialise(Touch touch)
    {
        touchID = touch.touchId;
        UpdateFromTouch(touch);
    }

    public void UpdateFromTouch(Touch touch)
    {
        if (!touch.inProgress)
        {
            trail.autodestruct = true;
            return;
        }

        transform.position = GetWorldPosition(touch);
    }

    public void TryCast()
    {
        // Get the total change in position since last FixedUpdate
        Vector3 delta = transform.position - previousPosition;

        // Cache a new previous position for next FixedUpdate
        previousPosition = transform.position;

        // .magnitude is expensive so it's worth calculating and caching
        float distanceTravelled = delta.magnitude;

        // Determine our active status based on how far we travelled since last FixedUpdate
        trail.emitting = isActive = distanceTravelled >= minWorldDistance;


        // If we didn't travel far enough, stop
        if (!isActive)
            return;

        foreach (var hit in Physics2D.CircleCastAll(transform.position, worldRadius, delta.normalized, distanceTravelled, hitMask))
        {
            Destroy(hit.collider.gameObject);
        }
    }

    public bool MatchTouch(Touch touch)
    {
        return touchID == touch.touchId;
    }

    private Vector3 GetWorldPosition(Touch touch)
    {
        Vector3 pos = SlashController.mainCamera.ScreenToWorldPoint(touch.screenPosition);
        pos.z = 0;
        return pos;
    }

    public void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}
