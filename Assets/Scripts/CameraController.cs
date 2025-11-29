using UnityEngine;

/// <summary>
/// Controls camera movement for viewing the simulation
/// </summary>
public class CameraController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float sprintMultiplier = 2f;
    [SerializeField] private float rotationSpeed = 100f;
    
    [Header("Mouse Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private bool invertY = false;
    
    private float pitch = 0f;
    private float yaw = 0f;
    private bool isMouseLookActive = false;
    
    void Start()
    {
        Vector3 rotation = transform.eulerAngles;
        pitch = rotation.x;
        yaw = rotation.y;
    }
    
    void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleMouseLook();
    }
    
    private void HandleMovement()
    {
        float currentSpeed = moveSpeed;
        
        // Sprint
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed *= sprintMultiplier;
        }
        
        // WASD movement
        Vector3 moveDirection = Vector3.zero;
        
        if (Input.GetKey(KeyCode.W))
            moveDirection += transform.forward;
        if (Input.GetKey(KeyCode.S))
            moveDirection -= transform.forward;
        if (Input.GetKey(KeyCode.A))
            moveDirection -= transform.right;
        if (Input.GetKey(KeyCode.D))
            moveDirection += transform.right;
        
        // Up/Down movement
        if (Input.GetKey(KeyCode.E))
            moveDirection += Vector3.up;
        if (Input.GetKey(KeyCode.Q))
            moveDirection -= Vector3.up;
        
        transform.position += moveDirection.normalized * currentSpeed * Time.deltaTime;
    }
    
    private void HandleRotation()
    {
        // Arrow key rotation
        if (Input.GetKey(KeyCode.LeftArrow))
            yaw -= rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightArrow))
            yaw += rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.UpArrow))
            pitch -= rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow))
            pitch += rotationSpeed * Time.deltaTime;
        
        pitch = Mathf.Clamp(pitch, -90f, 90f);
        transform.eulerAngles = new Vector3(pitch, yaw, 0f);
    }
    
    private void HandleMouseLook()
    {
        // Right mouse button for mouse look
        if (Input.GetMouseButtonDown(1))
        {
            isMouseLookActive = true;
            Cursor.lockState = CursorLockMode.Locked;
        }
        
        if (Input.GetMouseButtonUp(1))
        {
            isMouseLookActive = false;
            Cursor.lockState = CursorLockMode.None;
        }
        
        if (isMouseLookActive)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
            
            yaw += mouseX;
            pitch -= invertY ? -mouseY : mouseY;
            pitch = Mathf.Clamp(pitch, -90f, 90f);
            
            transform.eulerAngles = new Vector3(pitch, yaw, 0f);
        }
    }
}
