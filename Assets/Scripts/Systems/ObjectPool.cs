using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Generic object pooling system for efficient object reuse
/// </summary>
public class ObjectPool : MonoBehaviour
{
    private static ObjectPool instance;
    public static ObjectPool Instance => instance;

    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int initialSize = 10;
        public bool expandable = true;
        public int maxSize = 100;
    }

    [Header("Pool Configuration")]
    [SerializeField] private List<Pool> pools = new List<Pool>();

    private Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();
    private Dictionary<string, Pool> poolConfigs = new Dictionary<string, Pool>();
    private Dictionary<string, Transform> poolParents = new Dictionary<string, Transform>();
    private Dictionary<string, int> activeCount = new Dictionary<string, int>();

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        InitializePools();
    }

    private void InitializePools()
    {
        foreach (Pool pool in pools)
        {
            CreatePool(pool);
        }
    }

    private void CreatePool(Pool pool)
    {
        if (pool.prefab == null)
        {
            Debug.LogWarning($"Pool {pool.tag} has no prefab assigned!");
            return;
        }

        Queue<GameObject> objectPool = new Queue<GameObject>();

        // Create parent container
        GameObject parent = new GameObject($"Pool_{pool.tag}");
        parent.transform.SetParent(transform);
        poolParents[pool.tag] = parent.transform;

        // Instantiate initial objects
        for (int i = 0; i < pool.initialSize; i++)
        {
            GameObject obj = CreateNewPoolObject(pool, parent.transform);
            objectPool.Enqueue(obj);
        }

        poolDictionary[pool.tag] = objectPool;
        poolConfigs[pool.tag] = pool;
        activeCount[pool.tag] = 0;

        Debug.Log($"Pool '{pool.tag}' created with {pool.initialSize} objects");
    }

    private GameObject CreateNewPoolObject(Pool pool, Transform parent)
    {
        GameObject obj = Instantiate(pool.prefab, parent);
        obj.SetActive(false);

        // Add pooled object component for tracking
        PooledObject pooledObj = obj.GetComponent<PooledObject>();
        if (pooledObj == null)
        {
            pooledObj = obj.AddComponent<PooledObject>();
        }
        pooledObj.PoolTag = pool.tag;

        return obj;
    }

    /// <summary>
    /// Register a new pool at runtime
    /// </summary>
    public void RegisterPool(string tag, GameObject prefab, int initialSize = 10, bool expandable = true, int maxSize = 100)
    {
        if (poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool {tag} already exists!");
            return;
        }

        Pool newPool = new Pool
        {
            tag = tag,
            prefab = prefab,
            initialSize = initialSize,
            expandable = expandable,
            maxSize = maxSize
        };

        pools.Add(newPool);
        CreatePool(newPool);
    }

    /// <summary>
    /// Spawn an object from the pool
    /// </summary>
    public GameObject Spawn(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool with tag {tag} doesn't exist!");
            return null;
        }

        Queue<GameObject> pool = poolDictionary[tag];
        Pool config = poolConfigs[tag];

        GameObject objectToSpawn;

        if (pool.Count > 0)
        {
            objectToSpawn = pool.Dequeue();
        }
        else if (config.expandable && activeCount[tag] < config.maxSize)
        {
            objectToSpawn = CreateNewPoolObject(config, poolParents[tag]);
        }
        else
        {
            Debug.LogWarning($"Pool {tag} is at max capacity!");
            return null;
        }

        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;

        activeCount[tag]++;

        // Notify the object it's been spawned
        IPooledObject pooledInterface = objectToSpawn.GetComponent<IPooledObject>();
        pooledInterface?.OnSpawn();

        return objectToSpawn;
    }

    /// <summary>
    /// Spawn with parent transform
    /// </summary>
    public GameObject Spawn(string tag, Vector3 position, Quaternion rotation, Transform parent)
    {
        GameObject obj = Spawn(tag, position, rotation);
        if (obj != null)
        {
            obj.transform.SetParent(parent);
        }
        return obj;
    }

    /// <summary>
    /// Return an object to the pool
    /// </summary>
    public void Despawn(GameObject obj)
    {
        PooledObject pooledObj = obj.GetComponent<PooledObject>();

        if (pooledObj == null || !poolDictionary.ContainsKey(pooledObj.PoolTag))
        {
            Debug.LogWarning("Object is not from a pool, destroying instead.");
            Destroy(obj);
            return;
        }

        string tag = pooledObj.PoolTag;

        // Notify the object it's being despawned
        IPooledObject pooledInterface = obj.GetComponent<IPooledObject>();
        pooledInterface?.OnDespawn();

        obj.SetActive(false);
        obj.transform.SetParent(poolParents[tag]);

        poolDictionary[tag].Enqueue(obj);
        activeCount[tag]--;
    }

    /// <summary>
    /// Despawn after delay
    /// </summary>
    public void DespawnDelayed(GameObject obj, float delay)
    {
        StartCoroutine(DespawnCoroutine(obj, delay));
    }

    private System.Collections.IEnumerator DespawnCoroutine(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null && obj.activeInHierarchy)
        {
            Despawn(obj);
        }
    }

    /// <summary>
    /// Despawn all active objects of a specific pool
    /// </summary>
    public void DespawnAll(string tag)
    {
        if (!poolParents.ContainsKey(tag)) return;

        Transform parent = poolParents[tag];
        List<GameObject> toReturn = new List<GameObject>();

        foreach (Transform child in parent)
        {
            if (child.gameObject.activeInHierarchy)
            {
                toReturn.Add(child.gameObject);
            }
        }

        foreach (GameObject obj in toReturn)
        {
            Despawn(obj);
        }
    }

    /// <summary>
    /// Get pool statistics
    /// </summary>
    public int GetPoolSize(string tag)
    {
        return poolDictionary.ContainsKey(tag) ? poolDictionary[tag].Count : 0;
    }

    public int GetActiveCount(string tag)
    {
        return activeCount.ContainsKey(tag) ? activeCount[tag] : 0;
    }
}

/// <summary>
/// Component added to pooled objects for tracking
/// </summary>
public class PooledObject : MonoBehaviour
{
    public string PoolTag { get; set; }

    /// <summary>
    /// Return this object to its pool
    /// </summary>
    public void ReturnToPool()
    {
        ObjectPool.Instance?.Despawn(gameObject);
    }

    /// <summary>
    /// Return to pool after delay
    /// </summary>
    public void ReturnToPoolDelayed(float delay)
    {
        ObjectPool.Instance?.DespawnDelayed(gameObject, delay);
    }
}

/// <summary>
/// Interface for pooled objects to receive spawn/despawn callbacks
/// </summary>
public interface IPooledObject
{
    void OnSpawn();
    void OnDespawn();
}
