using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

/// <summary>
/// Central game manager handling game state, scene loading, and core game logic
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance => instance;

    public enum GameState
    {
        MainMenu,
        Loading,
        Playing,
        Paused,
        GameOver,
        Victory
    }

    [Header("Game Settings")]
    [SerializeField] private GameState currentState = GameState.MainMenu;
    [SerializeField] private bool pauseOnFocusLost = true;

    [Header("Scene Names")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string gameplayScene = "Gameplay";

    [Header("References")]
    [SerializeField] private GameObject playerPrefab;

    private bool isInitialized;
    private float playTime;

    // Events
    public event Action<GameState> OnGameStateChanged;
    public event Action OnGamePaused;
    public event Action OnGameResumed;
    public event Action OnGameOver;
    public event Action OnVictory;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized) return;

        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 1;

        isInitialized = true;
        Debug.Log("GameManager initialized");
    }

    void Update()
    {
        if (currentState == GameState.Playing)
        {
            playTime += Time.deltaTime;
        }

        HandlePauseInput();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (pauseOnFocusLost && currentState == GameState.Playing && !hasFocus)
        {
            PauseGame();
        }
    }

    private void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameState.Playing)
            {
                PauseGame();
            }
            else if (currentState == GameState.Paused)
            {
                ResumeGame();
            }
        }
    }

    public void SetGameState(GameState newState)
    {
        if (currentState == newState) return;

        GameState previousState = currentState;
        currentState = newState;

        OnGameStateChanged?.Invoke(newState);

        Debug.Log($"Game state changed: {previousState} -> {newState}");
    }

    public void StartNewGame()
    {
        playTime = 0f;
        StartCoroutine(LoadSceneAsync(gameplayScene, () =>
        {
            SetGameState(GameState.Playing);
            Time.timeScale = 1f;
            SpawnPlayer();
        }));
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing) return;

        SetGameState(GameState.Paused);
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        OnGamePaused?.Invoke();
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused) return;

        SetGameState(GameState.Playing);
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        OnGameResumed?.Invoke();
    }

    public void GameOver()
    {
        SetGameState(GameState.GameOver);
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        OnGameOver?.Invoke();
    }

    public void Victory()
    {
        SetGameState(GameState.Victory);
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        OnVictory?.Invoke();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        StartCoroutine(LoadSceneAsync(mainMenuScene, () =>
        {
            SetGameState(GameState.MainMenu);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }));
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        StartNewGame();
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator LoadSceneAsync(string sceneName, Action onComplete = null)
    {
        SetGameState(GameState.Loading);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            // Can broadcast loading progress here
            yield return null;
        }

        onComplete?.Invoke();
    }

    private void SpawnPlayer()
    {
        if (playerPrefab == null)
        {
            Debug.LogWarning("Player prefab not assigned!");
            return;
        }

        GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");
        Vector3 spawnPosition = spawnPoint != null ? spawnPoint.transform.position : Vector3.zero;
        Quaternion spawnRotation = spawnPoint != null ? spawnPoint.transform.rotation : Quaternion.identity;

        Instantiate(playerPrefab, spawnPosition, spawnRotation);
    }

    // Getters
    public GameState GetCurrentState() => currentState;
    public bool IsPlaying() => currentState == GameState.Playing;
    public bool IsPaused() => currentState == GameState.Paused;
    public float GetPlayTime() => playTime;
    public string GetFormattedPlayTime()
    {
        int hours = Mathf.FloorToInt(playTime / 3600);
        int minutes = Mathf.FloorToInt((playTime % 3600) / 60);
        int seconds = Mathf.FloorToInt(playTime % 60);
        return $"{hours:00}:{minutes:00}:{seconds:00}";
    }
}
