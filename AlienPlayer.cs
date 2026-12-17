
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class AlienPlayer : MonoBehaviour
{
    public float moveSpeed = 6f;

    private Rigidbody rb;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameOver)
        {
            movement = Vector2.zero;
            return;
        }

        movement = Vector2.zero;

        if (Keyboard.current == null) return;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            movement.y += 1;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            movement.y -= 1;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movement.x += 1;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movement.x -= 1;
    }

    void FixedUpdate()
    {
        Vector3 direction =
            new Vector3(movement.x, 0f, movement.y).normalized;

        rb.MovePosition(
            rb.position + direction * moveSpeed * Time.fixedDeltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Planet"))
        {
            GameManager.Instance.CollectPlanet();
            Destroy(other.gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Rock"))
        {
            GameManager.Instance.LoseGame();
        }
    }
}
