using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;  // Movement speed
    public float rotationSpeed = 700f;  // Rotation speed for turning
    
    public float gravity = -9.8f;  // Gravity force
    
    public GameObject projectilePrefab;  // Prefab for the projectile (e.g., bullet)
    public Transform shootPoint;  // Transform from where the projectile is fired
    public float projectileSpeed = 20f;  // Speed of the projectile

    private Animator animator;
    private CharacterController characterController;
    private Vector3 velocity;
    private float ySpeed;
    private float originalStepOffset;
    private float? lastGroundedTime;
    private float? jumpButtonPressedTime;

    private Camera mainCamera;
    public Transform AimCameraPoint; 
    public Transform DefaultCamera;

    private GameObject bullet; // Reference to the reusable bullet
    private Rigidbody bulletRb; // Rigidbody of the bullet

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        originalStepOffset = characterController.stepOffset;
        mainCamera = Camera.main;  // Get the main camera

        // Initialize the reusable bullet
        if (projectilePrefab)
        {
            bullet = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
            bulletRb = bullet.GetComponent<Rigidbody>();
            bullet.SetActive(false); // Disable it initially
        }
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovement();
        HandleAiming();
        HandleShooting();
    }

    private void HandleMovement()
    {
        if (Input.GetMouseButton(1)) // Right mouse button
        {
            animator.SetBool("IsMoving", false);
            animator.SetBool("IsMovingForward", false);
            animator.SetBool("IsMovingBackward", false);
            animator.SetBool("IsMovingLeft", false);
            animator.SetBool("IsMovingRight", false);
            return; // Exit the method to prevent movement
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 direction = mainCamera.transform.right * horizontalInput + mainCamera.transform.forward * verticalInput;
        direction.y = 0;

        if (direction.magnitude > 1f)
            direction.Normalize();

        float magnitude = direction.magnitude * speed;
        velocity = direction * magnitude;
        velocity.y += gravity * Time.deltaTime;

        characterController.Move(velocity * Time.deltaTime);

        if (direction.magnitude > 0f)
        {
            animator.SetBool("IsMoving", true);
            Quaternion toRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);

            animator.SetBool("IsMovingForward", verticalInput > 0);
            animator.SetBool("IsMovingBackward", verticalInput < 0);
            animator.SetBool("IsMovingLeft", horizontalInput < 0);
            animator.SetBool("IsMovingRight", horizontalInput > 0);
        }
        else
        {
            animator.SetBool("IsMoving", false);
            animator.SetBool("IsMovingForward", false);
            animator.SetBool("IsMovingBackward", false);
            animator.SetBool("IsMovingLeft", false);
            animator.SetBool("IsMovingRight", false);
        }
    }

    private void HandleAiming()
    {
        bool isAiming = Input.GetMouseButton(1);  // Right mouse button
        animator.SetBool("IsAiming", isAiming);
        if (isAiming)
        {
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, AimCameraPoint.position, 5f);
        }
        else
        {
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, DefaultCamera.position, 5f); 
        }
    }

    private void HandleShooting()
    {
        if (Input.GetMouseButton(1)) // Right mouse button
        {
            if (Input.GetMouseButtonDown(0)) // Left mouse button
            {
                Shoot();
            }
        }
    }

    private void Shoot()
    {
        if (bullet && shootPoint && bulletRb)
        {
            bullet.SetActive(true); // Activate the bullet
            bullet.transform.position = shootPoint.position; // Reset the position
            bullet.transform.rotation = shootPoint.rotation; // Reset the rotation
            bulletRb.velocity = shootPoint.forward * projectileSpeed; // Set velocity

            // Trigger shooting animation
            animator.SetTrigger("Shoot");
        }
    }
}
