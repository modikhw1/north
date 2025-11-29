using UnityEngine;
using System;

/// <summary>
/// Manages game score, combos, and multipliers
/// </summary>
public class ScoreManager : MonoBehaviour
{
    private static ScoreManager instance;
    public static ScoreManager Instance => instance;

    [Header("Score Settings")]
    [SerializeField] private int currentScore = 0;
    [SerializeField] private int highScore = 0;

    [Header("Combo Settings")]
    [SerializeField] private int currentCombo = 0;
    [SerializeField] private float comboTimeWindow = 2f;
    [SerializeField] private float multiplierPerCombo = 0.1f;
    [SerializeField] private int maxComboMultiplier = 10;

    private float lastScoreTime;
    private float currentMultiplier = 1f;

    // Events
    public event Action<int> OnScoreChanged;
    public event Action<int> OnComboChanged;
    public event Action<float> OnMultiplierChanged;
    public event Action<int> OnNewHighScore;

    private const string HIGH_SCORE_KEY = "HighScore";

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        LoadHighScore();
    }

    void Update()
    {
        CheckComboTimeout();
    }

    private void CheckComboTimeout()
    {
        if (currentCombo > 0 && Time.time - lastScoreTime > comboTimeWindow)
        {
            ResetCombo();
        }
    }

    public void AddScore(int points)
    {
        if (points <= 0) return;

        // Update combo
        float timeSinceLastScore = Time.time - lastScoreTime;
        if (timeSinceLastScore <= comboTimeWindow)
        {
            currentCombo++;
            UpdateMultiplier();
            OnComboChanged?.Invoke(currentCombo);
        }
        else if (currentCombo > 0)
        {
            ResetCombo();
        }

        lastScoreTime = Time.time;

        // Apply multiplier and add score
        int finalPoints = Mathf.RoundToInt(points * currentMultiplier);
        currentScore += finalPoints;

        OnScoreChanged?.Invoke(currentScore);

        // Check for high score
        if (currentScore > highScore)
        {
            highScore = currentScore;
            SaveHighScore();
            OnNewHighScore?.Invoke(highScore);
        }
    }

    private void UpdateMultiplier()
    {
        currentMultiplier = 1f + Mathf.Min(currentCombo * multiplierPerCombo, maxComboMultiplier - 1);
        OnMultiplierChanged?.Invoke(currentMultiplier);
    }

    public void ResetCombo()
    {
        if (currentCombo == 0) return;

        currentCombo = 0;
        currentMultiplier = 1f;
        OnComboChanged?.Invoke(currentCombo);
        OnMultiplierChanged?.Invoke(currentMultiplier);
    }

    public void ResetScore()
    {
        currentScore = 0;
        ResetCombo();
        OnScoreChanged?.Invoke(currentScore);
    }

    public void SubtractScore(int points)
    {
        currentScore = Mathf.Max(0, currentScore - points);
        ResetCombo();
        OnScoreChanged?.Invoke(currentScore);
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();
    }

    public void ResetHighScore()
    {
        highScore = 0;
        SaveHighScore();
    }

    // Getters
    public int GetScore() => currentScore;
    public int GetHighScore() => highScore;
    public int GetCombo() => currentCombo;
    public float GetMultiplier() => currentMultiplier;
    public bool IsNewHighScore() => currentScore >= highScore && currentScore > 0;
}
