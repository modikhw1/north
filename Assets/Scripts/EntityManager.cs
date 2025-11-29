using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages all entities in the simulation
/// </summary>
public class EntityManager : MonoBehaviour
{
    private static EntityManager instance;
    public static EntityManager Instance => instance;
    
    private Dictionary<string, Entity> entities = new Dictionary<string, Entity>();
    private List<Entity> entityList = new List<Entity>();
    
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    /// <summary>
    /// Register an entity with the manager
    /// </summary>
    public void RegisterEntity(Entity entity)
    {
        string id = entity.GetEntityID();
        if (!entities.ContainsKey(id))
        {
            entities.Add(id, entity);
            entityList.Add(entity);
            Debug.Log($"Entity registered: {id}");
        }
    }
    
    /// <summary>
    /// Unregister an entity from the manager
    /// </summary>
    public void UnregisterEntity(Entity entity)
    {
        string id = entity.GetEntityID();
        if (entities.ContainsKey(id))
        {
            entities.Remove(id);
            entityList.Remove(entity);
            Debug.Log($"Entity unregistered: {id}");
        }
    }
    
    /// <summary>
    /// Get entity by ID
    /// </summary>
    public Entity GetEntity(string id)
    {
        return entities.ContainsKey(id) ? entities[id] : null;
    }
    
    /// <summary>
    /// Get all entities
    /// </summary>
    public List<Entity> GetAllEntities()
    {
        return new List<Entity>(entityList);
    }
    
    /// <summary>
    /// Get entity count
    /// </summary>
    public int GetEntityCount()
    {
        return entityList.Count;
    }
    
    /// <summary>
    /// Clear all entities
    /// </summary>
    public void ClearAllEntities()
    {
        foreach (Entity entity in entityList)
        {
            if (entity != null)
            {
                Destroy(entity.gameObject);
            }
        }
        entities.Clear();
        entityList.Clear();
    }
}
