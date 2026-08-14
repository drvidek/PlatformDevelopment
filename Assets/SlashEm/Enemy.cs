using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    public float speedMin = 1, speedMax = 2;
    public Action onDestroy;
    private float _speed;

    public void Initialise()
    {
        _speed = Random.Range(speedMin, speedMax);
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
