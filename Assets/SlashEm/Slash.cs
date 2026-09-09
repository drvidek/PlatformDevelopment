using UnityEngine;
using System;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class Slash : MonoBehaviour
{
    [Serializable]
    public struct Data
    {
        public float minWorldDistance;

        public float worldRadius;

        public LayerMask hitMask;
    }

    public TrailRenderer trail;

    public Action onDestroy;

    public bool isActive { get; private set; }

    private int touchId;

    private Data data;

    // Used to calculate a valid slash distance
    private Vector3 previousPosition;

    public void Initialise(ScreenInteractionController.ScreenInteraction screenInteraction, Data data)
    {
        touchId = screenInteraction.Id;
        this.data = data;
        UpdateFromTouch(screenInteraction);
    }

    public void UpdateFromTouch(ScreenInteractionController.ScreenInteraction screenInteraction)
    {
        if (!screenInteraction.isPressed)
        {
            trail.autodestruct = true;
            return;
        }

        transform.position = screenInteraction.GetWorldPosition(SlashController.mainCamera);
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
        trail.emitting = isActive = distanceTravelled >= data.minWorldDistance;


        // If we didn't travel far enough, stop
        if (!isActive)
            return;

        foreach (var hit in Physics2D.CircleCastAll(transform.position, data.worldRadius, delta.normalized, distanceTravelled, data.hitMask))
        {
            hit.collider.GetComponent<Enemy>().Kill();
        }
    }

    public bool MatchTouch(ScreenInteractionController.ScreenInteraction touch)
    {
        return touchId == touch.Id;
    }

    private void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}
