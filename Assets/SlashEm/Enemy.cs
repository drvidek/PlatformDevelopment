using System;
using UnityEngine;
using Random = UnityEngine.Random;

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

    void OnDestroy()
    {
        onDestroy?.Invoke();
    }
}
