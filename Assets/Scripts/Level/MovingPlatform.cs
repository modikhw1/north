using UnityEngine;

/// <summary>
/// Moving platform that can carry the player
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    public enum MovementType
    {
        PingPong,
        Loop,
        OneWay
    }

    [Header("Movement")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float speed = 3f;
    [SerializeField] private MovementType movementType = MovementType.PingPong;
    [SerializeField] private float waitTime = 1f;

    [Header("Options")]
    [SerializeField] private bool startOnTrigger = false;
    [SerializeField] private bool rotateToPath = false;
    [SerializeField] private float rotationSpeed = 5f;

    private int currentWaypointIndex = 0;
    private int direction = 1;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private bool isMoving = true;
    private Vector3 lastPosition;
    private Transform playerOnPlatform;

    void Start()
    {
        if (waypoints.Length == 0)
        {
            Debug.LogWarning("MovingPlatform has no waypoints!");
            enabled = false;
            return;
        }

        transform.position = waypoints[0].position;
        lastPosition = transform.position;

        if (startOnTrigger)
        {
            isMoving = false;
        }
    }

    void FixedUpdate()
    {
        if (!isMoving || waypoints.Length == 0) return;

        if (isWaiting)
        {
            waitTimer -= Time.fixedDeltaTime;
            if (waitTimer <= 0)
            {
                isWaiting = false;
            }
            return;
        }

        // Move towards current waypoint
        Vector3 targetPosition = waypoints[currentWaypointIndex].position;
        Vector3 newPosition = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.fixedDeltaTime);

        // Calculate movement delta for carrying objects
        Vector3 movementDelta = newPosition - transform.position;
        transform.position = newPosition;

        // Rotate to face movement direction
        if (rotateToPath && movementDelta != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movementDelta.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }

        // Move player with platform
        if (playerOnPlatform != null)
        {
            playerOnPlatform.position += movementDelta;
        }

        // Check if reached waypoint
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            OnReachedWaypoint();
        }

        lastPosition = transform.position;
    }

    private void OnReachedWaypoint()
    {
        // Start waiting
        if (waitTime > 0)
        {
            isWaiting = true;
            waitTimer = waitTime;
        }

        // Calculate next waypoint
        switch (movementType)
        {
            case MovementType.PingPong:
                if (currentWaypointIndex >= waypoints.Length - 1)
                {
                    direction = -1;
                }
                else if (currentWaypointIndex <= 0)
                {
                    direction = 1;
                }
                currentWaypointIndex += direction;
                break;

            case MovementType.Loop:
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
                break;

            case MovementType.OneWay:
                if (currentWaypointIndex < waypoints.Length - 1)
                {
                    currentWaypointIndex++;
                }
                else
                {
                    isMoving = false;
                }
                break;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPlatform = other.transform;

            if (startOnTrigger && !isMoving)
            {
                isMoving = true;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPlatform = null;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if player is on top
            foreach (ContactPoint contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f) // Player is on top
                {
                    playerOnPlatform = collision.transform;
                    break;
                }
            }

            if (startOnTrigger && !isMoving)
            {
                isMoving = true;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerOnPlatform = null;
        }
    }

    public void StartMoving()
    {
        isMoving = true;
    }

    public void StopMoving()
    {
        isMoving = false;
    }

    public void ResetPlatform()
    {
        currentWaypointIndex = 0;
        direction = 1;
        isWaiting = false;
        isMoving = !startOnTrigger;

        if (waypoints.Length > 0)
        {
            transform.position = waypoints[0].position;
        }
    }

    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = Color.yellow;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;

            Gizmos.DrawSphere(waypoints[i].position, 0.3f);

            if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }

        // Draw loop line
        if (movementType == MovementType.Loop && waypoints.Length > 1)
        {
            if (waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
            {
                Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
            }
        }
    }
}
