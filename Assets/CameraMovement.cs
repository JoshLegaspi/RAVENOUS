using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float mouseSensitivity = 2f;  // Mouse sensitivity for look rotation
    public float verticalLookLimit = 80f;  // Maximum vertical angle (look up/down)
    
    private Transform player;
    private float xRotation = 0f;  // Vertical rotation
    private float yRotation = 0f;  // Horizontal rotation

    // Start is called before the first frame update
    void Start()
    {
        player = transform.parent;  // Assume the camera is a child of the player
        Cursor.lockState = CursorLockMode.Locked;  // Hide and lock the cursor in the center of the screen
        Cursor.visible = false;  // Optionally hide the cursor
    }

    // Update is called once per frame
    void Update()
    {
        // Get mouse input for looking around
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Horizontal rotation (yaw) is applied to the player (player's body)
        yRotation += mouseX;
        player.rotation = Quaternion.Euler(0f, yRotation, 0f);  // Rotate player horizontally

        // Vertical rotation (pitch) is applied to the camera
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalLookLimit, verticalLookLimit);  // Prevent over-rotation
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);  // Rotate camera vertically
    }
}
