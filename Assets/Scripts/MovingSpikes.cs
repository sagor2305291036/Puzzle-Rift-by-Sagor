
using UnityEngine;

public class MovingSpikes : MonoBehaviour
{
    [Header("Movement")]
    public float moveDistance = 2f;
    public float moveSpeed = 2f;

    [Header("Direction")]
    public bool startMovingUp = true;

    [Header("Timing")]
    public float timeOffset = 0f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float direction = startMovingUp ? 1f : -1f;

        float movement = Mathf.PingPong(
            Time.time * moveSpeed + timeOffset,
            moveDistance
        ) * direction;

        transform.position = startPosition +
            Vector3.up * movement;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.ReportPlayerHit();
        }
    }
}
