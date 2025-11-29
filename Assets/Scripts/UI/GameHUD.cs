using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the game's HUD elements
/// </summary>
public class GameHUD : MonoBehaviour
{
    [Header("Health Display")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image healthFill;
    [SerializeField] private Gradient healthGradient;

    [Header("Shield Display")]
    [SerializeField] private Slider shieldBar;
    [SerializeField] private TextMeshProUGUI shieldText;

    [Header("Score Display")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextMeshProUGUI multiplierText;

    [Header("Crosshair")]
    [SerializeField] private GameObject crosshair;
    [SerializeField] private Image crosshairImage;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color enemyColor = Color.red;
    [SerializeField] private Color interactColor = Color.green;

    [Header("Interaction Prompt")]
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private TextMeshProUGUI promptText;

    [Header("Minimap")]
    [SerializeField] private RawImage minimapImage;
    [SerializeField] private Camera minimapCamera;

    [Header("Ammo Display")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private Image weaponIcon;

    [Header("Timer")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private bool showTimer = false;

    [Header("Damage Indicator")]
    [SerializeField] private Image damageVignette;
    [SerializeField] private float damageVignetteIntensity = 0.5f;
    [SerializeField] private float vignetteFadeSpeed = 2f;

    private PlayerHealth playerHealth;
    private PlayerInteraction playerInteraction;
    private float vignetteAlpha = 0f;

    void Start()
    {
        // Find player components
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerInteraction = player.GetComponent<PlayerInteraction>();

            // Subscribe to events
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += UpdateHealthDisplay;
                playerHealth.OnShieldChanged += UpdateShieldDisplay;
                playerHealth.OnDamageTaken += OnDamageTaken;
            }

            if (playerInteraction != null)
            {
                playerInteraction.OnInteractableFound += ShowInteractionPrompt;
                playerInteraction.OnInteractableLost += HideInteractionPrompt;
            }
        }

        // Subscribe to score events
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScoreDisplay;
            ScoreManager.Instance.OnComboChanged += UpdateComboDisplay;
            ScoreManager.Instance.OnMultiplierChanged += UpdateMultiplierDisplay;
        }

        // Initialize displays
        InitializeHUD();
    }

    void Update()
    {
        UpdateDamageVignette();

        if (showTimer && timerText != null)
        {
            UpdateTimer();
        }
    }

    private void InitializeHUD()
    {
        if (playerHealth != null)
        {
            UpdateHealthDisplay(playerHealth.GetCurrentHealth(), playerHealth.GetMaxHealth());
            UpdateShieldDisplay(playerHealth.GetCurrentShield(), playerHealth.GetMaxShield());
        }

        if (ScoreManager.Instance != null)
        {
            UpdateScoreDisplay(ScoreManager.Instance.GetScore());
        }

        HideInteractionPrompt(null);

        if (damageVignette != null)
        {
            SetVignetteAlpha(0f);
        }
    }

    private void UpdateHealthDisplay(float current, float max)
    {
        if (healthBar != null)
        {
            healthBar.maxValue = max;
            healthBar.value = current;
        }

        if (healthText != null)
        {
            healthText.text = $"{Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
        }

        if (healthFill != null && healthGradient != null)
        {
            healthFill.color = healthGradient.Evaluate(current / max);
        }
    }

    private void UpdateShieldDisplay(float current, float max)
    {
        if (shieldBar != null)
        {
            shieldBar.maxValue = max;
            shieldBar.value = current;
        }

        if (shieldText != null)
        {
            shieldText.text = $"{Mathf.CeilToInt(current)}";
        }
    }

    private void UpdateScoreDisplay(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString("N0");
        }
    }

    private void UpdateComboDisplay(int combo)
    {
        if (comboText != null)
        {
            comboText.gameObject.SetActive(combo > 1);
            comboText.text = $"x{combo} COMBO!";
        }
    }

    private void UpdateMultiplierDisplay(float multiplier)
    {
        if (multiplierText != null)
        {
            multiplierText.gameObject.SetActive(multiplier > 1f);
            multiplierText.text = $"x{multiplier:F1}";
        }
    }

    private void ShowInteractionPrompt(IInteractable interactable)
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(true);
        }

        if (promptText != null)
        {
            promptText.text = interactable.GetInteractionPrompt();
        }

        SetCrosshairColor(interactColor);
    }

    private void HideInteractionPrompt(IInteractable interactable)
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        SetCrosshairColor(normalColor);
    }

    public void SetCrosshairColor(Color color)
    {
        if (crosshairImage != null)
        {
            crosshairImage.color = color;
        }
    }

    public void ShowCrosshair(bool show)
    {
        if (crosshair != null)
        {
            crosshair.SetActive(show);
        }
    }

    public void UpdateAmmoDisplay(int current, int reserve)
    {
        if (ammoText != null)
        {
            ammoText.text = $"{current} / {reserve}";
        }
    }

    public void SetWeaponIcon(Sprite icon)
    {
        if (weaponIcon != null && icon != null)
        {
            weaponIcon.sprite = icon;
        }
    }

    private void OnDamageTaken(float damage)
    {
        vignetteAlpha = damageVignetteIntensity;
    }

    private void UpdateDamageVignette()
    {
        if (damageVignette == null) return;

        if (vignetteAlpha > 0)
        {
            vignetteAlpha -= vignetteFadeSpeed * Time.deltaTime;
            vignetteAlpha = Mathf.Max(0, vignetteAlpha);
            SetVignetteAlpha(vignetteAlpha);
        }
    }

    private void SetVignetteAlpha(float alpha)
    {
        if (damageVignette != null)
        {
            Color c = damageVignette.color;
            c.a = alpha;
            damageVignette.color = c;
        }
    }

    private void UpdateTimer()
    {
        if (GameManager.Instance != null)
        {
            timerText.text = GameManager.Instance.GetFormattedPlayTime();
        }
    }

    void OnDestroy()
    {
        // Unsubscribe from events
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthDisplay;
            playerHealth.OnShieldChanged -= UpdateShieldDisplay;
            playerHealth.OnDamageTaken -= OnDamageTaken;
        }

        if (playerInteraction != null)
        {
            playerInteraction.OnInteractableFound -= ShowInteractionPrompt;
            playerInteraction.OnInteractableLost -= HideInteractionPrompt;
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreDisplay;
            ScoreManager.Instance.OnComboChanged -= UpdateComboDisplay;
            ScoreManager.Instance.OnMultiplierChanged -= UpdateMultiplierDisplay;
        }
    }
}
