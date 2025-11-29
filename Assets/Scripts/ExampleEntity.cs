using UnityEngine;

/// <summary>
/// Example entity implementation - can be used as a template
/// </summary>
public class ExampleEntity : Entity
{
    [Header("Example Entity Settings")]
    [SerializeField] private Color entityColor = Color.white;
    [SerializeField] private float wanderRadius = 10f;
    
    private Vector3 targetPosition;
    private Renderer entityRenderer;
    
    protected override void Initialize()
    {
        entityRenderer = GetComponent<Renderer>();
        if (entityRenderer != null)
        {
            entityRenderer.material.color = entityColor;
        }
        
        // Register with EntityManager
        if (EntityManager.Instance != null)
        {
            EntityManager.Instance.RegisterEntity(this);
        }
        
        SetRandomTarget();
    }
    
    protected override void UpdateEntity()
    {
        // Move towards target
        Vector3 direction = (targetPosition - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        
        // Check if reached target
        if (Vector3.Distance(transform.position, targetPosition) < 0.5f)
        {
            SetRandomTarget();
        }
        
        // Ensure entity stays within world bounds
        if (!IsWithinWorldBounds())
        {
            Vector3 worldCenter = Vector3.zero;
            targetPosition = worldCenter;
        }
    }
    
    private void SetRandomTarget()
    {
        Vector3 randomOffset = new Vector3(
            Random.Range(-wanderRadius, wanderRadius),
            Random.Range(-wanderRadius, wanderRadius),
            Random.Range(-wanderRadius, wanderRadius)
        );
        
        targetPosition = transform.position + randomOffset;
    }
    
    void OnDestroy()
    {
        // Unregister from EntityManager
        if (EntityManager.Instance != null)
        {
            EntityManager.Instance.UnregisterEntity(this);
        }
    }
}
