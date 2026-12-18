using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    private VisualElement pausePanel;
    private VisualElement gameOverPanel;
    private VisualElement howToPlayPanel;

    private Label pauseText;
    private Label settingLabel;
    private Label howToPlayLabel;
    private Label gameOverText;

    private Button pauseResumeButton;
    private Button pauseRestartButton;
    private Button pauseSettingButton;
    private Button pauseCloseButton;
    private Button pauseExitButton;

    private Button infoButton;
    private Button playButton;
    private Button howToPlayCloseButton;
    private bool openedFromPause = false;

    private Button gameOverRestartButton;
    private Button gameOverSettingButton;
    private Button gameOverExitButton;

    private bool isPaused = false;
    private bool isGameOver = false;
    public bool IsGameOver => isGameOver;

    private PlayerController playerController;
    private Obstacle getObstacle;
    private SettingsMenu settingsMenu;

    private const string HOW_TO_PLAY_KEY = "HasSeenHowToPlay";
    public bool IsHowToPlayOpen => howToPlayPanel != null && howToPlayPanel.style.display == DisplayStyle.Flex;

    private void Awake()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        settingsMenu = GetComponent<SettingsMenu>();
        playerController = FindFirstObjectByType<PlayerController>();
        getObstacle = FindFirstObjectByType<Obstacle>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        VisualElement root = uiDocument.rootVisualElement;

        howToPlayPanel = root.Q<VisualElement>("HowToPlayPanel");
        pausePanel = root.Q<VisualElement>("PausePanel");
        gameOverPanel = root.Q<VisualElement>("GameOverPanel");

        pauseText = root.Q<Label>("PauseLabel");
        settingLabel = root.Q<Label>("SettingLabel");
        howToPlayLabel = root.Q<Label>("HowToPlayLabel");
        gameOverText = root.Q<Label>("GameOverLabel");

        if (pausePanel != null)
        {
            pausePanel.style.display = DisplayStyle.None;
            infoButton = pausePanel.Q<Button>("InfoButton");
            pauseResumeButton = pausePanel.Q<Button>("ResumeButton");
            pauseRestartButton = pausePanel.Q<Button>("RestartButton");
            pauseSettingButton = pausePanel.Q<Button>("SettingButton");
            pauseCloseButton = pausePanel.Q<Button>("CloseButton");
            pauseExitButton = pausePanel.Q<Button>("ExitButton");
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.style.display = DisplayStyle.None;
            gameOverRestartButton = gameOverPanel.Q<Button>("RestartButton");
            gameOverExitButton = gameOverPanel.Q<Button>("ExitButton");
        }

        if (howToPlayPanel != null)
        {
            howToPlayPanel.style.display = DisplayStyle.None;
            playButton = howToPlayPanel.Q<Button>("PlayButton");
            howToPlayCloseButton = howToPlayPanel.Q<Button>("CloseButton");
        }

        if (pauseResumeButton != null) pauseResumeButton.clicked += ResumeGame;
        if (pauseRestartButton != null) pauseRestartButton.clicked += RestartGame;
        if (pauseSettingButton != null) pauseSettingButton.clicked += OpenSettings;
        if (pauseCloseButton != null) pauseCloseButton.clicked += ResumeGame;
        if (pauseExitButton != null) pauseExitButton.clicked += ExitGame;

        if (gameOverRestartButton != null) gameOverRestartButton.clicked += RestartGame;
        if (gameOverExitButton != null) gameOverExitButton.clicked += ExitGame;

        if (infoButton != null) infoButton.clicked += OpenHowToPlayFromPause;
        if (playButton != null) playButton.clicked += CloseHowToPlay;
        if (howToPlayCloseButton != null) howToPlayCloseButton.clicked += CloseHowToPlay;

        if (PlayerPrefs.GetInt(HOW_TO_PLAY_KEY, 0) == 0 && howToPlayPanel != null)
        {
            openedFromPause = false;
            howToPlayPanel.style.display = DisplayStyle.Flex;
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        if (isPaused && pauseText != null)
        {
            PlayerController.BlinkText(pauseText, 0.5f);
            PlayerController.BlinkText(settingLabel, 0.5f);
            PlayerController.BlinkText(howToPlayLabel, 0.5f);
        }
        else if (isGameOver && gameOverText != null)
        {
            PlayerController.BlinkText(gameOverText, 0.5f);
        }

        if (isGameOver) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsHowToPlayOpen)
            {
                if (openedFromPause) CloseHowToPlay();
            }
            else if (settingsMenu != null && settingsMenu.IsOpen)
                settingsMenu.BackButton();
            else if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    private void OpenHowToPlayFromPause()
    {
        openedFromPause = true;
        if (pausePanel != null) pausePanel.style.display = DisplayStyle.None;
        if (howToPlayPanel != null) howToPlayPanel.style.display = DisplayStyle.Flex;
    }

    private void CloseHowToPlay()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.style.display = DisplayStyle.None;

        if (openedFromPause)
        {
            openedFromPause = false;
            if (pausePanel != null) pausePanel.style.display = DisplayStyle.Flex;
        }
        else
        {
            PlayerPrefs.SetInt(HOW_TO_PLAY_KEY, 1);
            PlayerPrefs.Save();
            Time.timeScale = 1f;
        }
    }

    void PauseGame()
    {
        isPaused = true;
        pausePanel.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.style.display = DisplayStyle.None;
        Time.timeScale = 1f;
    }

    public void ShowGameOver()
    {
        FindFirstObjectByType<TimeStopController>()?.ResetTimeStop();
        isGameOver = true;
        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.style.display = DisplayStyle.None;
        gameOverPanel.style.display = DisplayStyle.Flex;
    }

    void RestartGame()
    {
        FindFirstObjectByType<TimeStopController>()?.ResetTimeStop();
        isPaused = false;
        isGameOver = false;
        Time.timeScale = 1f;

        pausePanel.style.display = DisplayStyle.None;
        gameOverPanel.style.display = DisplayStyle.None;

        foreach (Obstacle obs in FindObjectsByType<Obstacle>(FindObjectsSortMode.None))
        {
            obs.ResetObstacle();
        }

        if (playerController != null)
        {
            playerController.ResetPlayer();
        }
    }

    void OpenSettings()
    {
        pausePanel.style.display = DisplayStyle.None;
        gameOverPanel.style.display = DisplayStyle.None;

        if (settingsMenu != null)
        {
            settingsMenu.OpenSettings();
        }
    }

    public void OnSettingsClosed()
    {
        if (isGameOver)
            gameOverPanel.style.display = DisplayStyle.Flex;
        else if (isPaused)
            pausePanel.style.display = DisplayStyle.Flex;
    }

    void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        if (pauseResumeButton != null) pauseResumeButton.clicked -= ResumeGame;
        if (pauseRestartButton != null) pauseRestartButton.clicked -= RestartGame;
        if (pauseSettingButton != null) pauseSettingButton.clicked -= OpenSettings;
        if (pauseCloseButton != null) pauseCloseButton.clicked -= ResumeGame;
        if (pauseExitButton != null) pauseExitButton.clicked -= ExitGame;

        if (gameOverRestartButton != null) gameOverRestartButton.clicked -= RestartGame;
        if (gameOverExitButton != null) gameOverExitButton.clicked -= ExitGame;

        if (infoButton != null) infoButton.clicked -= OpenHowToPlayFromPause;
        if (playButton != null) playButton.clicked -= CloseHowToPlay;
        if (howToPlayCloseButton != null) howToPlayCloseButton.clicked -= CloseHowToPlay;
    }
}