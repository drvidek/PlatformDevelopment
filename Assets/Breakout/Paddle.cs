using UnityEngine;

public class Paddle : MonoBehaviour, IRestart
{
    [Tooltip("How fast the paddle can move towards the touch input")]
    [SerializeField] private float speed;

    public void GetPointer(ScreenInteractionController.ScreenInteraction interaction)
    {
        // Camera.main is expensive but for simplicity we will use it here
        MoveTowards(interaction.GetWorldPosition(Camera.main));
    }

    public void MoveTowards(Vector2 position)
    {
        // Construct a target based on the input x position, but keeping the current y and z positions
        Vector3 target = new Vector3(position.x, transform.position.y, transform.position.z);

        // Move our current position towards that target with our speed
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    public void Restart()
    {
        transform.position = new(0, transform.position.y, transform.position.z);
    }
}
