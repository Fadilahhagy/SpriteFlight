using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private AudioSource bgmAudioSource;

    private VisualElement settingsPanel;
    private Label mainMenuText;

    private Button startGameButton;
    private Button settingButton;
    private Button backButton;
    private Button closeButton;
    private Button exitButton;

    private SliderInt bgmSlider;
    private SliderInt sfxSlider;

    private VisualElement bgmFill;
    private VisualElement sfxFill;
    private Label bgmBarLabel;
    private Label sfxBarLabel;

    private const string BGM_PREFIX = "BGM Volume ";
    private const string SFX_PREFIX = "SFX Volume ";

    private void Awake()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        VisualElement root = uiDocument.rootVisualElement;

        mainMenuText = root.Q<Label>("MenuLabel") ?? root.Q<Label>("MainMenuText");
        startGameButton = root.Q<Button>("StartButton") ?? root.Q<Button>("StartLabel");
        settingButton = root.Q<Button>("SettingButton") ?? root.Q<Button>("SettingLabel");
        backButton = root.Q<Button>("BackButton");
        closeButton = root.Q<Button>("CloseButton");
        exitButton = root.Q<Button>("ExitButton") ?? root.Q<Button>("ExitLabel");
        settingsPanel = root.Q<VisualElement>("SettingsPanel");

        if (settingsPanel != null)
            settingsPanel.style.display = DisplayStyle.None;

        bgmSlider = root.Q<SliderInt>("BgmSlider");
        sfxSlider = root.Q<SliderInt>("SfxSlider");

        SetupCustomBar(bgmSlider, out bgmFill, out bgmBarLabel);
        SetupCustomBar(sfxSlider, out sfxFill, out sfxBarLabel);

        int savedBgm = PlayerPrefs.GetInt("BgmVolume", 80);
        int savedSfx = PlayerPrefs.GetInt("SfxVolume", 80);

        if (bgmSlider != null)
        {
            bgmSlider.value = savedBgm;
            bgmSlider.RegisterValueChangedCallback(OnBgmChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSfx;
            sfxSlider.RegisterValueChangedCallback(OnSfxChanged);
        }

        ApplyBgmVolume(savedBgm);
        ApplySfxVolume(savedSfx);

        if (startGameButton != null)
            startGameButton.clicked += StartGame;
        if (settingButton != null)
            settingButton.clicked += OpenSettings;
        if (backButton != null)
            backButton.clicked += CloseSettings;
        if (closeButton != null)
            closeButton.clicked += CloseSettings;
        if (exitButton != null)
            exitButton.clicked += ExitGame;
    }

    private void SetupCustomBar(SliderInt slider, out VisualElement fill, out Label centerLabel)
    {
        fill = null;
        centerLabel = null;
        if (slider == null) return;

        VisualElement dragContainer = slider.Q<VisualElement>("unity-drag-container");
        VisualElement tracker = slider.Q<VisualElement>("unity-tracker");

        if (tracker != null)
        {
            fill = new VisualElement();
            fill.AddToClassList("unity-base-slider__fill");
            fill.pickingMode = PickingMode.Ignore;
            tracker.Add(fill);
        }

        if (dragContainer != null)
        {
            centerLabel = new Label();
            centerLabel.AddToClassList("slider-bar-text");
            centerLabel.pickingMode = PickingMode.Ignore;
            dragContainer.Add(centerLabel);
        }
    }

    private void UpdateBarVisual(VisualElement fill, Label label, string prefix, int value)
    {
        if (fill != null)
        {
            fill.style.display = (value <= 0) ? DisplayStyle.None : DisplayStyle.Flex;
            fill.style.width = Length.Percent(value);
        }

        if (label != null)
        {
            label.text = $"{prefix}{value}%";
        }
    }

    private void OnBgmChanged(ChangeEvent<int> evt)
    {
        ApplyBgmVolume(evt.newValue);
        PlayerPrefs.SetInt("BgmVolume", evt.newValue);
    }

    private void OnSfxChanged(ChangeEvent<int> evt)
    {
        ApplySfxVolume(evt.newValue);
        PlayerPrefs.SetInt("SfxVolume", evt.newValue);
    }

    private void ApplyBgmVolume(int value)
    {
        if (bgmAudioSource != null)
            bgmAudioSource.volume = value / 100f;

        UpdateBarVisual(bgmFill, bgmBarLabel, BGM_PREFIX, value);
    }

    private void ApplySfxVolume(int value)
    {
        UpdateBarVisual(sfxFill, sfxBarLabel, SFX_PREFIX, value);
    }

    private void SetMainMenuVisible(bool visible)
    {
        DisplayStyle display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        if (mainMenuText != null) mainMenuText.style.display = display;
        if (startGameButton != null) startGameButton.style.display = display;
        if (settingButton != null) settingButton.style.display = display;
        if (exitButton != null) exitButton.style.display = display;
    }

    private void StartGame()
    {
        Time.timeScale = 1f;
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game");
    }

    private void OpenSettings()
    {
        SetMainMenuVisible(false);

        if (settingsPanel != null)
            settingsPanel.style.display = DisplayStyle.Flex;
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.style.display = DisplayStyle.None;

        PlayerPrefs.Save();
        SetMainMenuVisible(true);
    }

    private void ExitGame()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (bgmSlider != null) bgmSlider.UnregisterValueChangedCallback(OnBgmChanged);
        if (sfxSlider != null) sfxSlider.UnregisterValueChangedCallback(OnSfxChanged);
        if (startGameButton != null) startGameButton.clicked -= StartGame;
        if (settingButton != null) settingButton.clicked -= OpenSettings;
        if (backButton != null) backButton.clicked -= CloseSettings;
        if (closeButton != null) closeButton.clicked -= CloseSettings;
        if (exitButton != null) exitButton.clicked -= ExitGame;
    }
}