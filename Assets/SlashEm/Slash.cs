using UnityEngine;
using System;
using Pointer = Multi.PointerController.Pointer;

public class Slash : MonoBehaviour
{
    public int touchID;

    public TrailRenderer trail;

    [Tooltip("How many world units a slice must travel in one frame to be considered full power")]
    public float requiredDistance = 2f;

    public int precision = 15;

    public LayerMask hitMask;

    public Action onDestroy;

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
        transform.position = pointer.GetWorldPosition(SlashController.mainCamera);
    }

    public void Cast()
    {
        Vector3[] points = new Vector3[trail.positionCount];
        trail.GetPositions(points);

        if (ApproximateLength(points) < requiredDistance) return;

        int _1 = Mathf.Max(1, trail.positionCount / precision);
        Vector2 start, end, direction;

        for (int i = 0; i < points.Length - 1; i += _1)
        {
            start = points[i];
            int next = Mathf.Min(i + _1, points.Length - 1);
            end = points[next];
            direction = (end - start).normalized;
            float distance = Vector3.Distance(start, end);
            foreach (var hit in Physics2D.RaycastAll(start, direction, distance, hitMask))
            {
                Destroy(hit.collider.gameObject);
            }
        }
    }

    private float ApproximateLength(Vector3[] points)
    {
        int _1 = Mathf.Max(1, trail.positionCount / precision);
        float totalLength = 0;
        for (int i = 0; i < points.Length - 1; i += _1)
        {
            int next = Mathf.Min(i + _1, points.Length - 1);
            totalLength += Vector3.Distance(points[i], points[next]);
        }
        return totalLength;
    }

    public void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}
