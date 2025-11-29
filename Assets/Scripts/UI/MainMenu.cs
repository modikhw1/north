using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Manages main menu functionality
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject loadingPanel;

    [Header("Main Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;

    [Header("Play Panel")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadGameButton;
    [SerializeField] private Button levelSelectButton;

    [Header("Loading Screen")]
    [SerializeField] private Slider loadingBar;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private string[] loadingTips;

    [Header("Animation")]
    [SerializeField] private Animator menuAnimator;
    [SerializeField] private float transitionDuration = 0.3f;

    private CanvasGroup currentPanelGroup;

    void Start()
    {
        SetupButtonListeners();

        // Check for existing save
        if (SaveSystem.Instance != null && !SaveSystem.Instance.SaveExists())
        {
            if (continueButton != null)
                continueButton.interactable = false;

            if (loadGameButton != null)
                loadGameButton.interactable = false;
        }

        // Show main panel
        ShowPanel(mainPanel);
    }

    private void SetupButtonListeners()
    {
        // Main buttons
        if (playButton != null)
            playButton.onClick.AddListener(() => ShowPanel(playPanel));

        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueGame);

        if (optionsButton != null)
            optionsButton.onClick.AddListener(() => ShowPanel(optionsPanel));

        if (creditsButton != null)
            creditsButton.onClick.AddListener(() => ShowPanel(creditsPanel));

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuit);

        // Play panel buttons
        if (newGameButton != null)
            newGameButton.onClick.AddListener(OnNewGame);

        if (loadGameButton != null)
            loadGameButton.onClick.AddListener(OnLoadGame);

        if (levelSelectButton != null)
            levelSelectButton.onClick.AddListener(OnLevelSelect);
    }

    public void ShowPanel(GameObject panel)
    {
        // Hide all panels
        mainPanel?.SetActive(false);
        playPanel?.SetActive(false);
        optionsPanel?.SetActive(false);
        creditsPanel?.SetActive(false);

        // Show requested panel
        if (panel != null)
        {
            panel.SetActive(true);

            if (menuAnimator != null)
            {
                menuAnimator.SetTrigger("Show");
            }
        }
    }

    public void OnBackToMain()
    {
        ShowPanel(mainPanel);
    }

    private void OnNewGame()
    {
        StartCoroutine(LoadGameWithScreen(() =>
        {
            GameManager.Instance?.StartNewGame();
        }));
    }

    private void OnContinueGame()
    {
        StartCoroutine(LoadGameWithScreen(() =>
        {
            // Load saved game
            if (SaveSystem.Instance != null)
            {
                GameSaveData data = SaveSystem.Instance.LoadGame();
                if (data != null)
                {
                    // Apply save data...
                    GameManager.Instance?.StartNewGame();
                }
            }
        }));
    }

    private void OnLoadGame()
    {
        OnContinueGame();
    }

    private void OnLevelSelect()
    {
        // Implement level select screen
        Debug.Log("Level select not yet implemented");
    }

    private void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator LoadGameWithScreen(System.Action onComplete)
    {
        // Show loading screen
        ShowPanel(loadingPanel);

        // Show random tip
        if (tipText != null && loadingTips.Length > 0)
        {
            tipText.text = loadingTips[Random.Range(0, loadingTips.Length)];
        }

        // Simulate loading
        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * 0.5f; // Adjust speed as needed

            if (loadingBar != null)
                loadingBar.value = progress;

            if (loadingText != null)
                loadingText.text = $"Loading... {Mathf.RoundToInt(progress * 100)}%";

            yield return null;
        }

        onComplete?.Invoke();
    }

    // Called by Options panel
    public void ApplyOptions()
    {
        PlayerPrefs.Save();
        ShowPanel(mainPanel);
    }
}
