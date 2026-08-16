using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Action onDestroy;
    private float _speed;

    public void Initialise(float speed)
    {
        _speed = speed;
    }

    public void Move()
    {
        transform.position = Vector3.MoveTowards(transform.position, Vector3.zero, _speed * Time.deltaTime);
    }

    public void Kill()
    {
        onDestroy?.Invoke();
        // Destroy(gameObject);
    }
}
