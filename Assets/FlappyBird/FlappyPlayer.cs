using UnityEngine;

public class FlappyPlayer : MonoBehaviour, IRestart
{
    [SerializeField] private float jumpPower;
    private Rigidbody2D rb;
    private Vector3 homePosition;
    private ScoreKeeper scoreKeeper;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        scoreKeeper = GetComponent<ScoreKeeper>();
        homePosition = transform.position;
    }

    public void Jump()
    {
        if (!RoundManager.Singleton.roundActive)
            return;

        rb.linearVelocity = Vector2.up * jumpPower;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // We could make this 'IStop' behaviour
        // But since this event is the reason to stop, it's clearer to put it here directly
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        RoundManager.Singleton.EndGame();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (RoundManager.Singleton.roundActive && collision.attachedRigidbody && collision.attachedRigidbody.GetComponent<PipePair>())
        {
            scoreKeeper.IncreaseScore(1);
        }
    }

    public void Restart()
    {
        rb.simulated = true;
        transform.position = homePosition;
    }
}
