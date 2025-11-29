using UnityEngine;

/// <summary>
/// Base class for all entities in the simulation
/// </summary>
public abstract class Entity : MonoBehaviour
{
    [Header("Entity Properties")]
    [SerializeField] protected string entityID;
    [SerializeField] protected float moveSpeed = 5f;
    
    protected bool isActive = true;
    
    protected virtual void Awake()
    {
        if (string.IsNullOrEmpty(entityID))
        {
            entityID = System.Guid.NewGuid().ToString();
        }
    }
    
    protected virtual void Start()
    {
        Initialize();
    }
    
    protected virtual void Update()
    {
        if (isActive)
        {
            UpdateEntity();
        }
    }
    
    /// <summary>
    /// Initialize the entity
    /// </summary>
    protected abstract void Initialize();
    
    /// <summary>
    /// Update logic for the entity
    /// </summary>
    protected abstract void UpdateEntity();
    
    public virtual void Activate()
    {
        isActive = true;
    }
    
    public virtual void Deactivate()
    {
        isActive = false;
    }
    
    public string GetEntityID()
    {
        return entityID;
    }
    
    public bool IsWithinWorldBounds()
    {
        Vector3 worldSize = WorldSimulator.Instance.GetWorldSize();
        Vector3 pos = transform.position;
        
        return Mathf.Abs(pos.x) <= worldSize.x / 2f &&
               Mathf.Abs(pos.y) <= worldSize.y / 2f &&
               Mathf.Abs(pos.z) <= worldSize.z / 2f;
    }
}
