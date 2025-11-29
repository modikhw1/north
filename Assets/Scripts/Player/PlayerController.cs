using UnityEngine;

/// <summary>
/// First/Third person player controller with movement, jumping, and interaction
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 10f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -19.62f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;
    
    [Header("Camera Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float maxLookAngle = 90f;
    
    [Header("Crouch Settings")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1f;
    [SerializeField] private float crouchTransitionSpeed = 10f;
    
    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isCrouching;
    private bool isRunning;
    private float xRotation = 0f;
    private float currentSpeed;
    private float targetHeight;
    
    // Events
    public delegate void PlayerAction();
    public event PlayerAction OnJump;
    public event PlayerAction OnLand;
    public event PlayerAction OnCrouch;
    public event PlayerAction OnStand;
    
    private bool wasGrounded;
    
    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        targetHeight = standingHeight;
        currentSpeed = walkSpeed;
    }
    
    void Update()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleJump();
        HandleCrouch();
        HandleMouseLook();
        ApplyGravity();
        UpdateCrouchHeight();
    }
    
    private void HandleGroundCheck()
    {
        wasGrounded = isGrounded;
        
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
        else
        {
            isGrounded = controller.isGrounded;
        }
        
        // Landing event
        if (!wasGrounded && isGrounded)
        {
            OnLand?.Invoke();
        }
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }
    
    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        // Determine current speed
        isRunning = Input.GetKey(KeyCode.LeftShift) && !isCrouching;
        if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (isRunning)
            currentSpeed = runSpeed;
        else
            currentSpeed = walkSpeed;
        
        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        controller.Move(move * currentSpeed * Time.deltaTime);
    }
    
    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded && !isCrouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            OnJump?.Invoke();
        }
    }
    
    private void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.C))
        {
            if (isCrouching)
            {
                // Check if there's room to stand
                if (CanStand())
                {
                    isCrouching = false;
                    targetHeight = standingHeight;
                    OnStand?.Invoke();
                }
            }
            else
            {
                isCrouching = true;
                targetHeight = crouchingHeight;
                OnCrouch?.Invoke();
            }
        }
    }
    
    private bool CanStand()
    {
        float checkHeight = standingHeight - crouchingHeight;
        Vector3 checkPosition = transform.position + Vector3.up * crouchingHeight;
        return !Physics.Raycast(checkPosition, Vector3.up, checkHeight);
    }
    
    private void UpdateCrouchHeight()
    {
        float currentHeight = controller.height;
        float newHeight = Mathf.Lerp(currentHeight, targetHeight, crouchTransitionSpeed * Time.deltaTime);
        
        float heightDifference = newHeight - currentHeight;
        controller.height = newHeight;
        
        // Adjust position to prevent floating
        if (heightDifference < 0)
        {
            controller.Move(new Vector3(0, heightDifference / 2, 0));
        }
    }
    
    private void HandleMouseLook()
    {
        if (cameraTransform == null) return;
        
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
    
    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    
    public bool IsGrounded() => isGrounded;
    public bool IsCrouching() => isCrouching;
    public bool IsRunning() => isRunning;
    public float GetCurrentSpeed() => currentSpeed;
    
    public void SetMouseSensitivity(float sensitivity)
    {
        mouseSensitivity = sensitivity;
    }
    
    public void ToggleCursor(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
