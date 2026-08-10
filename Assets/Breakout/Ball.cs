using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour, IReset, IStop
{
    public const float maximumAngle = 90f;
    private Rigidbody2D rb;
    private ScoreKeeper scoreKeeper;
    private UIManager uiManager;

    [SerializeField] private float speed = 3;

    [Range(0, maximumAngle)]
    public float minimumAngle;

    private Transform follow;

    private bool caught = false;

    private bool catchable = false;

    private Vector3 homePosition;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        homePosition = transform.position;
        scoreKeeper = GetComponent<ScoreKeeper>();
        uiManager = FindAnyObjectByType<UIManager>();
        Reset();
    }

    public void Update()
    {
        if (caught)
        {
            transform.position = new Vector3(follow.position.x, transform.position.y, 0);

            if (!catchable)
            {
                caught = false;
                rb.linearVelocity = Vector2.down * speed;
            }

            return;
        }
        ApplyVelocityCorrection();
    }

    private void ApplyVelocityCorrection()
    {
        var direction = rb.linearVelocity.normalized;

        // Get the target vertical direction, preferring upwards if there isn't one
        Vector3 pureDirection = new Vector3(0, direction.y == 0 ? 1 : Mathf.Sign(direction.y), 0);

        // If the dot product is less than our desired angle...
        if (Vector3.Dot(pureDirection, direction) * maximumAngle < minimumAngle)
        {
            // Get the raw angle between our current direction and the pure direction
            float signedAngle = Vector3.SignedAngle(pureDirection, direction, Vector3.forward);

            // Get the sign of that angle
            float angleDirection = Mathf.Sign(signedAngle);

            // Get the degrees allowed
            float angleRotation = (maximumAngle - minimumAngle) * angleDirection;

            // Rotate the pure direction using the desired angle
            Vector3 finalDirection = Quaternion.AngleAxis(angleRotation, Vector3.forward) * pureDirection;

            // That informs our final velocity
            rb.linearVelocity = finalDirection * speed;
        }

        if (rb.linearVelocity.magnitude != speed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.parent?.GetComponent<Paddle>())
        {
            if (catchable)
            {
                rb.linearVelocity = Vector2.zero;
                caught = true;
                follow = collision.transform;
            }
        }
        if (collision.gameObject.GetComponent<Brick>())
        {
            collision.gameObject.SetActive(false);
            scoreKeeper.IncreaseScore(1);
            uiManager.UpdateCurrentScore(scoreKeeper.Score);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.tag == "Killzone")
        {
            uiManager.UpdateCurrentHighscore(scoreKeeper.TryToSaveHighScore("Breakout") ? scoreKeeper.Score : scoreKeeper.GetHighscore("Breakout"));

            RoundManager.Singleton.EndGame();
        }
    }

    public void SetCatchable(bool value)
    {
        catchable = value;
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
    }

    public void Reset()
    {
        rb.simulated = true;

        transform.position = homePosition;
        rb.linearVelocity = Random.insideUnitCircle.normalized * speed;
    }
}
