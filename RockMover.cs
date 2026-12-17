
using UnityEngine;

public class RockMover : MonoBehaviour
{
    public Vector3 moveDirection = Vector3.right;
    public float moveDistance = 3f;
    public float moveSpeed = 2f;

    private Vector3 startingPosition;

    void Start()
    {
        startingPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance
        );

        transform.position =
            startingPosition +
            moveDirection.normalized * movement;
    }
}
