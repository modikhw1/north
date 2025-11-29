using UnityEngine;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

/// <summary>
/// Handles saving and loading game data
/// </summary>
public class SaveSystem : MonoBehaviour
{
    private static SaveSystem instance;
    public static SaveSystem Instance => instance;

    [Header("Save Settings")]
    [SerializeField] private string saveFileName = "gamesave";
    [SerializeField] private string saveFileExtension = ".sav";
    [SerializeField] private bool useEncryption = false;

    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName + saveFileExtension);

    // Events
    public event Action OnSaveStarted;
    public event Action OnSaveCompleted;
    public event Action OnLoadStarted;
    public event Action OnLoadCompleted;
    public event Action<string> OnSaveError;
    public event Action<string> OnLoadError;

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
    /// Save game data to file
    /// </summary>
    public void SaveGame(GameSaveData data)
    {
        OnSaveStarted?.Invoke();

        try
        {
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream stream = new FileStream(SavePath, FileMode.Create))
            {
                if (useEncryption)
                {
                    string json = JsonUtility.ToJson(data);
                    string encrypted = EncryptString(json);
                    formatter.Serialize(stream, encrypted);
                }
                else
                {
                    formatter.Serialize(stream, data);
                }
            }

            Debug.Log($"Game saved to: {SavePath}");
            OnSaveCompleted?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Save failed: {e.Message}");
            OnSaveError?.Invoke(e.Message);
        }
    }

    /// <summary>
    /// Load game data from file
    /// </summary>
    public GameSaveData LoadGame()
    {
        if (!SaveExists())
        {
            Debug.LogWarning("No save file found!");
            OnLoadError?.Invoke("No save file found");
            return null;
        }

        OnLoadStarted?.Invoke();

        try
        {
            BinaryFormatter formatter = new BinaryFormatter();
            GameSaveData data;

            using (FileStream stream = new FileStream(SavePath, FileMode.Open))
            {
                if (useEncryption)
                {
                    string encrypted = formatter.Deserialize(stream) as string;
                    string decrypted = DecryptString(encrypted);
                    data = JsonUtility.FromJson<GameSaveData>(decrypted);
                }
                else
                {
                    data = formatter.Deserialize(stream) as GameSaveData;
                }
            }

            Debug.Log("Game loaded successfully!");
            OnLoadCompleted?.Invoke();
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load failed: {e.Message}");
            OnLoadError?.Invoke(e.Message);
            return null;
        }
    }

    /// <summary>
    /// Quick save using PlayerPrefs
    /// </summary>
    public void QuickSave(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
        PlayerPrefs.Save();
    }

    public string QuickLoad(string key, string defaultValue = "")
    {
        return PlayerPrefs.GetString(key, defaultValue);
    }

    public void QuickSave(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
    }

    public int QuickLoadInt(string key, int defaultValue = 0)
    {
        return PlayerPrefs.GetInt(key, defaultValue);
    }

    public void QuickSave(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    public float QuickLoadFloat(string key, float defaultValue = 0f)
    {
        return PlayerPrefs.GetFloat(key, defaultValue);
    }

    /// <summary>
    /// Delete save file
    /// </summary>
    public void DeleteSave()
    {
        if (SaveExists())
        {
            File.Delete(SavePath);
            Debug.Log("Save file deleted");
        }
    }

    /// <summary>
    /// Check if save file exists
    /// </summary>
    public bool SaveExists()
    {
        return File.Exists(SavePath);
    }

    /// <summary>
    /// Get save file info
    /// </summary>
    public SaveFileInfo GetSaveInfo()
    {
        if (!SaveExists()) return null;

        FileInfo fileInfo = new FileInfo(SavePath);
        return new SaveFileInfo
        {
            fileName = fileInfo.Name,
            filePath = fileInfo.FullName,
            fileSize = fileInfo.Length,
            lastModified = fileInfo.LastWriteTime
        };
    }

    // Simple XOR encryption (for basic protection, not secure)
    private string EncryptString(string input)
    {
        string key = SystemInfo.deviceUniqueIdentifier;
        char[] output = new char[input.Length];

        for (int i = 0; i < input.Length; i++)
        {
            output[i] = (char)(input[i] ^ key[i % key.Length]);
        }

        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(new string(output)));
    }

    private string DecryptString(string input)
    {
        string key = SystemInfo.deviceUniqueIdentifier;
        byte[] bytes = Convert.FromBase64String(input);
        string decoded = System.Text.Encoding.UTF8.GetString(bytes);
        char[] output = new char[decoded.Length];

        for (int i = 0; i < decoded.Length; i++)
        {
            output[i] = (char)(decoded[i] ^ key[i % key.Length]);
        }

        return new string(output);
    }
}

/// <summary>
/// Container for all save data
/// </summary>
[Serializable]
public class GameSaveData
{
    // Player data
    public float playerHealth;
    public float playerPositionX;
    public float playerPositionY;
    public float playerPositionZ;
    public float playerRotationY;

    // Game progress
    public int currentLevel;
    public int score;
    public float playTime;
    public string[] unlockedLevels;
    public string[] collectedItems;

    // Settings
    public float masterVolume;
    public float musicVolume;
    public float sfxVolume;
    public int qualityLevel;

    // Timestamp
    public string saveDate;

    public GameSaveData()
    {
        saveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    public void SetPlayerPosition(Vector3 position)
    {
        playerPositionX = position.x;
        playerPositionY = position.y;
        playerPositionZ = position.z;
    }

    public Vector3 GetPlayerPosition()
    {
        return new Vector3(playerPositionX, playerPositionY, playerPositionZ);
    }
}

/// <summary>
/// Save file metadata
/// </summary>
public class SaveFileInfo
{
    public string fileName;
    public string filePath;
    public long fileSize;
    public DateTime lastModified;
}
