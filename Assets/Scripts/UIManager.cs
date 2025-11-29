using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages UI elements for the simulation
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text simulationTimeText;
    [SerializeField] private Text entityCountText;
    [SerializeField] private Text fpsText;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Slider timeScaleSlider;
    
    private float fpsUpdateInterval = 0.5f;
    private float fpsTimer = 0f;
    private int frameCount = 0;
    private float currentFps = 0f;
    
    void Start()
    {
        if (pauseButton != null)
            pauseButton.onClick.AddListener(TogglePause);
        
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetSimulation);
        
        if (timeScaleSlider != null)
            timeScaleSlider.onValueChanged.AddListener(OnTimeScaleChanged);
    }
    
    void Update()
    {
        UpdateUI();
        UpdateFPS();
    }
    
    private void UpdateUI()
    {
        if (WorldSimulator.Instance != null)
        {
            if (simulationTimeText != null)
            {
                float simTime = WorldSimulator.Instance.GetSimulationTime();
                simulationTimeText.text = $"Time: {simTime:F2}s";
            }
        }
        
        if (EntityManager.Instance != null)
        {
            if (entityCountText != null)
            {
                int entityCount = EntityManager.Instance.GetEntityCount();
                entityCountText.text = $"Entities: {entityCount}";
            }
        }
    }
    
    private void UpdateFPS()
    {
        frameCount++;
        fpsTimer += Time.unscaledDeltaTime;
        
        if (fpsTimer >= fpsUpdateInterval)
        {
            currentFps = frameCount / fpsTimer;
            frameCount = 0;
            fpsTimer = 0f;
            
            if (fpsText != null)
            {
                fpsText.text = $"FPS: {currentFps:F0}";
            }
        }
    }
    
    private void TogglePause()
    {
        // Implement pause/resume logic
        Debug.Log("Pause/Resume toggled");
    }
    
    private void ResetSimulation()
    {
        // Implement reset logic
        Debug.Log("Simulation reset");
    }
    
    private void OnTimeScaleChanged(float value)
    {
        if (WorldSimulator.Instance != null)
        {
            WorldSimulator.Instance.SetTimeScale(value);
        }
    }
}
