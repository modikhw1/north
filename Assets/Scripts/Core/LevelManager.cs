using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Manages level loading, progression, and checkpoints
/// </summary>
public class LevelManager : MonoBehaviour
{
    private static LevelManager instance;
    public static LevelManager Instance => instance;

    [System.Serializable]
    public class LevelData
    {
        public string sceneName;
        public string displayName;
        public bool isUnlocked;
        public int requiredStars;
        public int earnedStars;
    }

    [Header("Level Configuration")]
    [SerializeField] private List<LevelData> levels = new List<LevelData>();
    [SerializeField] private int currentLevelIndex = 0;

    [Header("Checkpoint System")]
    [SerializeField] private Vector3 currentCheckpoint;
    [SerializeField] private int currentCheckpointIndex = -1;

    private List<Vector3> checkpoints = new List<Vector3>();
    private bool hasActiveCheckpoint;

    // Events
    public event Action<int> OnLevelLoaded;
    public event Action<int> OnLevelCompleted;
    public event Action<Vector3> OnCheckpointReached;
    public event Action<float> OnLoadProgress;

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
        // Unlock first level by default
        if (levels.Count > 0)
        {
            levels[0].isUnlocked = true;
        }
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levels.Count)
        {
            Debug.LogError($"Invalid level index: {levelIndex}");
            return;
        }

        LevelData level = levels[levelIndex];

        if (!level.isUnlocked)
        {
            Debug.LogWarning($"Level {level.displayName} is locked!");
            return;
        }

        currentLevelIndex = levelIndex;
        ResetCheckpoints();

        StartCoroutine(LoadLevelAsync(level.sceneName));
    }

    public void LoadNextLevel()
    {
        int nextIndex = currentLevelIndex + 1;

        if (nextIndex < levels.Count)
        {
            LoadLevel(nextIndex);
        }
        else
        {
            Debug.Log("No more levels! Game complete!");
            GameManager.Instance?.Victory();
        }
    }

    public void RestartCurrentLevel()
    {
        LoadLevel(currentLevelIndex);
    }

    private IEnumerator LoadLevelAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            OnLoadProgress?.Invoke(progress);
            yield return null;
        }

        OnLoadProgress?.Invoke(1f);
        asyncLoad.allowSceneActivation = true;

        yield return new WaitForSeconds(0.1f);

        OnLevelLoaded?.Invoke(currentLevelIndex);
    }

    public void CompleteLevel(int starsEarned = 0)
    {
        if (currentLevelIndex < levels.Count)
        {
            LevelData currentLevel = levels[currentLevelIndex];
            currentLevel.earnedStars = Mathf.Max(currentLevel.earnedStars, starsEarned);

            // Unlock next level
            int nextIndex = currentLevelIndex + 1;
            if (nextIndex < levels.Count)
            {
                levels[nextIndex].isUnlocked = true;
            }

            OnLevelCompleted?.Invoke(currentLevelIndex);
        }
    }

    // Checkpoint System
    public void RegisterCheckpoint(Vector3 position, int index = -1)
    {
        if (index < 0)
        {
            checkpoints.Add(position);
            index = checkpoints.Count - 1;
        }
        else if (index < checkpoints.Count)
        {
            checkpoints[index] = position;
        }
        else
        {
            while (checkpoints.Count <= index)
            {
                checkpoints.Add(Vector3.zero);
            }
            checkpoints[index] = position;
        }
    }

    public void SetCheckpoint(Vector3 position, int index)
    {
        if (index <= currentCheckpointIndex) return;

        currentCheckpoint = position;
        currentCheckpointIndex = index;
        hasActiveCheckpoint = true;

        OnCheckpointReached?.Invoke(position);
        Debug.Log($"Checkpoint {index} reached at {position}");
    }

    public void ResetCheckpoints()
    {
        checkpoints.Clear();
        currentCheckpointIndex = -1;
        hasActiveCheckpoint = false;
    }

    public Vector3 GetSpawnPosition()
    {
        if (hasActiveCheckpoint)
        {
            return currentCheckpoint;
        }

        GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");
        return spawnPoint != null ? spawnPoint.transform.position : Vector3.zero;
    }

    // Getters
    public int GetCurrentLevelIndex() => currentLevelIndex;
    public LevelData GetCurrentLevel() => currentLevelIndex < levels.Count ? levels[currentLevelIndex] : null;
    public List<LevelData> GetAllLevels() => new List<LevelData>(levels);
    public bool HasCheckpoint() => hasActiveCheckpoint;
    public int GetCheckpointIndex() => currentCheckpointIndex;

    public bool IsLevelUnlocked(int index)
    {
        return index >= 0 && index < levels.Count && levels[index].isUnlocked;
    }

    public int GetTotalStars()
    {
        int total = 0;
        foreach (var level in levels)
        {
            total += level.earnedStars;
        }
        return total;
    }
}
