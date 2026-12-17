
using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Mouse Look")]
    public float mouseSensitivity = 2f;
    public Transform playerCamera;

    private float verticalRotation = 0f;
    private float horizontalRotation = 0f;

    private Vector3 startingPlayerPosition;
    private Vector3 startingCameraPosition;

    void Start()
    {
        startingPlayerPosition = transform.position;

        if (playerCamera != null)
        {
            startingCameraPosition = playerCamera.position;

            Vector3 angles = playerCamera.eulerAngles;
            horizontalRotation = angles.y;
            verticalRotation = angles.x;

            if (verticalRotation > 180f)
                verticalRotation -= 360f;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (playerCamera == null)
            return;

        // Read mouse movement
        float mouseX =
            Input.GetAxis("Mouse X") * mouseSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotate the camera horizontally
        horizontalRotation += mouseX;

        // Rotate the camera vertically
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(
            verticalRotation, -80f, 80f
        );

        // Rotate the camera without moving its position
        playerCamera.rotation = Quaternion.Euler(
            verticalRotation,
            horizontalRotation,
            0f
        );

        // Keep player and camera positions fixed
        transform.position = startingPlayerPosition;
        playerCamera.position = startingCameraPosition;

        // Release the mouse
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Lock the mouse again
        if (Cursor.lockState == CursorLockMode.None &&
            Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
