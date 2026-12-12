using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    private VisualElement pausePanel;
    private VisualElement gameOverPanel;

    private Label pauseText;
    private Label gameOverText;

    private Button pauseResumeButton;
    private Button pauseRestartButton;
    private Button pauseSettingButton;
    private Button pauseCloseButton;
    private Button pauseExitButton;

    private Button gameOverRestartButton;
    private Button gameOverSettingButton;
    private Button gameOverExitButton;

    private bool isPaused = false;
    private bool isGameOver = false;

    private PlayerController playerController;
    private Obstacle getObstacle;
    private SettingsMenu settingsMenu;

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

        pausePanel      = root.Q<VisualElement>("PausePanel");
        gameOverPanel   = root.Q<VisualElement>("GameOverPanel");

        pauseText       = root.Q<Label>("PauseLabel");
        gameOverText    = root.Q<Label>("GameOverLabel");

        pausePanel.style.display    = DisplayStyle.None;
        gameOverPanel.style.display = DisplayStyle.None;

        pauseResumeButton   = pausePanel.Q<Button>("ResumeButton");
        pauseRestartButton  = pausePanel.Q<Button>("RestartButton");
        pauseSettingButton  = pausePanel.Q<Button>("SettingButton");
        pauseCloseButton    = pausePanel.Q<Button>("CloseButton");
        pauseExitButton     = pausePanel.Q<Button>("ExitButton");

        gameOverRestartButton   = gameOverPanel.Q<Button>("RestartButton");
        gameOverExitButton      = gameOverPanel.Q<Button>("ExitButton");

        pauseResumeButton.clicked   += ResumeGame;
        pauseRestartButton.clicked  += RestartGame;
        pauseSettingButton.clicked  += OpenSettings;
        pauseCloseButton.clicked    += ResumeGame;
        pauseExitButton.clicked     += ExitGame;

        gameOverRestartButton.clicked   += RestartGame;
        gameOverExitButton.clicked      += ExitGame;
    }

    void Update()
    {
        if (isPaused && pauseText != null)
        {
            PlayerController.BlinkText(pauseText, 0.5f);
        } 
        else if (isGameOver && gameOverText != null)
        {
            PlayerController.BlinkText(gameOverText, 0.5f);
        }

        if (isGameOver) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) 
        {
            if (settingsMenu != null && settingsMenu.IsOpen)
                settingsMenu.BackButton();
            else if(isPaused)
                ResumeGame();
            else
                PauseGame();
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
        isGameOver = true;
        isPaused = false;
        Time.timeScale = 1f;
        pausePanel.style.display = DisplayStyle.None;
        gameOverPanel.style.display = DisplayStyle.Flex;
    }

    void RestartGame()
    {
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
        else if(isPaused) 
            pausePanel.style.display = DisplayStyle.Flex;
    }

    void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        if (pauseResumeButton   != null) pauseResumeButton.clicked  -= ResumeGame;
        if (pauseRestartButton  != null) pauseRestartButton.clicked -= RestartGame;
        if (pauseSettingButton  != null) pauseSettingButton.clicked -= OpenSettings;
        if (pauseCloseButton    != null) pauseSettingButton.clicked -= ResumeGame;
        if (pauseExitButton     != null) pauseExitButton.clicked    -= ExitGame;

        if (gameOverRestartButton   != null) gameOverRestartButton.clicked  -= RestartGame;
        if (gameOverExitButton      != null) gameOverExitButton.clicked     -= ExitGame;
    }

}
