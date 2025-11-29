using UnityEngine;

/// <summary>
/// Main controller for the world simulation
/// </summary>
public class WorldSimulator : MonoBehaviour
{
    [Header("Simulation Settings")]
    [SerializeField] private float timeScale = 1f;
    [SerializeField] private bool isPaused = false;
    
    [Header("World Parameters")]
    [SerializeField] private Vector3 worldSize = new Vector3(100f, 50f, 100f);
    [SerializeField] private int maxEntities = 1000;
    
    private static WorldSimulator instance;
    public static WorldSimulator Instance => instance;
    
    private float simulationTime = 0f;
    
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
    
    void Start()
    {
        InitializeWorld();
    }
    
    void Update()
    {
        if (!isPaused)
        {
            simulationTime += Time.deltaTime * timeScale;
            UpdateSimulation();
        }
    }
    
    private void InitializeWorld()
    {
        Debug.Log("World Simulator initialized");
        // Add initialization logic here
    }
    
    private void UpdateSimulation()
    {
        // Add simulation update logic here
    }
    
    public void PauseSimulation()
    {
        isPaused = true;
    }
    
    public void ResumeSimulation()
    {
        isPaused = false;
    }
    
    public void SetTimeScale(float scale)
    {
        timeScale = Mathf.Max(0f, scale);
    }
    
    public float GetSimulationTime()
    {
        return simulationTime;
    }
    
    public Vector3 GetWorldSize()
    {
        return worldSize;
    }
}
