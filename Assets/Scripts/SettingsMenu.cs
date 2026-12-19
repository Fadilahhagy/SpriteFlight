using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private PlayerController playerController;

    private PauseMenu pauseMenu;
    private VisualElement settingsPanel;
    private SliderInt bgmSlider;
    private SliderInt sfxSlider;
    private DropdownField resolutionDropdown;
    private RadioButtonGroup displayModeRadioGroup;
    private Button backButton;
    private Button closeButton;

    private VisualElement bgmFill;
    private VisualElement sfxFill;
    private Label bgmBarLabel;
    private Label sfxBarLabel;

    private const string BGM_PREFIX = "BGM Volume ";
    private const string SFX_PREFIX = "SFX Volume ";

    private readonly Vector2Int[] presetResolutions = new Vector2Int[]
    {
        new Vector2Int(2560, 1440),
        new Vector2Int(1920, 1080),
        new Vector2Int(1600, 900),
        new Vector2Int(1366, 768),
        new Vector2Int(1280, 720),
    };
    private readonly List<Vector2Int> filteredResolutions = new List<Vector2Int>();

    public bool IsOpen { get; private set; } = false;

    private void Awake()
    {
        if (uiDocument == null) uiDocument = GetComponent<UIDocument>();
        pauseMenu = GetComponent<PauseMenu>();

        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
    }

    void Start()
    {
        VisualElement root = uiDocument.rootVisualElement;

        settingsPanel = root.Q<VisualElement>("SettingsPanel");
        if (settingsPanel != null)
            settingsPanel.style.display = DisplayStyle.None;

        bgmSlider               = root.Q<SliderInt>("BgmSlider");
        sfxSlider               = root.Q<SliderInt>("SfxSlider");
        displayModeRadioGroup   = root.Q<RadioButtonGroup>("DisplayModeGroup");
        resolutionDropdown      = root.Q<DropdownField>("ResolutionDropdown");
        backButton              = root.Q<Button>("BackButton");
        closeButton = settingsPanel != null
                    ? settingsPanel.Q<Button>("CloseButton")
                    : root.Q<Button>("CloseButton");

        SetupCustomBar(bgmSlider, out bgmFill, out bgmBarLabel);
        SetupCustomBar(sfxSlider, out sfxFill, out sfxBarLabel);

        int savedBgm = PlayerPrefs.GetInt("BgmVolume", 80);
        int savedSfx = PlayerPrefs.GetInt("SfxVolume", 80);

        bgmSlider.value = savedBgm;
        sfxSlider.value = savedSfx;

        ApplyBgmVolume(savedBgm);
        ApplySfxVolume(savedSfx);

        bgmSlider.RegisterValueChangedCallback(OnBgmChanged);
        sfxSlider.RegisterValueChangedCallback(OnSfxChanged);
        if (backButton != null) backButton.clicked += BackButton;
        if (closeButton != null) closeButton.clicked += CloseButton;
        #if UNITY_WEBGL
                if (displayModeRadioGroup != null)
                    displayModeRadioGroup.style.display = DisplayStyle.None;

                if (resolutionDropdown != null)
                    resolutionDropdown.style.display = DisplayStyle.None;
        #else
        SetupDisplaySettings();
        #endif
    }

    private void SetupDisplaySettings()
    {
        filteredResolutions.Clear();
        List<string> resolutionChoices = new List<string>();

        foreach (Vector2Int res in presetResolutions)
        {
            filteredResolutions.Add(res);
            resolutionChoices.Add($"{res.x} x {res.y}");
        }

        int savedFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1);
        int savedResIndex = Mathf.Clamp(PlayerPrefs.GetInt("ResolutionIndex", 1), 0, filteredResolutions.Count - 1);

        if (displayModeRadioGroup != null)
        {
            displayModeRadioGroup.choices = new List<string> { "Fullscreen", "Bordered" };
            displayModeRadioGroup.SetValueWithoutNotify(savedFullscreen == 1 ? 0 : 1);
            displayModeRadioGroup.RegisterValueChangedCallback(OnDisplayModeChanged);
        }

        if (resolutionDropdown != null)
        {
            resolutionDropdown.choices = resolutionChoices;
            resolutionDropdown.index = savedResIndex;
            resolutionDropdown.RegisterValueChangedCallback(OnResolutionChanged);
        }

        ApplyScreenSettings(savedFullscreen == 1, savedResIndex);
    }

    private void OnDisplayModeChanged(ChangeEvent<int> evt)
    {
        bool isFullscreen = (evt.newValue == 0);
        int resIndex = (resolutionDropdown != null)
            ? resolutionDropdown.index
            : PlayerPrefs.GetInt("ResolutionIndex", 0);

        PlayerPrefs.SetInt("IsFullscreen", isFullscreen ? 1 : 0);
        ApplyScreenSettings(isFullscreen, resIndex);
    }

    private void OnResolutionChanged(ChangeEvent<string> evt)
    {
        int resIndex = resolutionDropdown.index;
        bool isFullscreen = (displayModeRadioGroup != null)
            ? (displayModeRadioGroup.value == 0)
            : (PlayerPrefs.GetInt("IsFullscreen", 1) == 1);

        PlayerPrefs.SetInt("ResolutionIndex", resIndex);
        ApplyScreenSettings(isFullscreen, resIndex);
    }

    private void ApplyScreenSettings(bool isFullscreen, int resIndex)
    {
        if (filteredResolutions.Count == 0) return;

        resIndex = Mathf.Clamp(resIndex, 0, filteredResolutions.Count - 1);
        Vector2Int targetRes = filteredResolutions[resIndex];
        FullScreenMode mode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;

        Screen.SetResolution(targetRes.x, targetRes.y, mode);
        Debug.Log($"[Settings] Mode:{mode} | Resolution:{targetRes.x} x {targetRes.y}");
    }

    private void SetupCustomBar(SliderInt slider, out VisualElement fill, out Label centerLabel)
    {
        VisualElement dragContainer = slider.Q<VisualElement>("unity-drag-container");
        VisualElement tracker = slider.Q<VisualElement>("unity-tracker");

        fill = new VisualElement();
        fill.AddToClassList("unity-base-slider__fill");
        fill.pickingMode = PickingMode.Ignore;
        tracker.Add(fill);

        centerLabel = new Label();
        centerLabel.AddToClassList("slider-bar-text");
        centerLabel.pickingMode = PickingMode.Ignore;
        dragContainer.Add(centerLabel);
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

    public void OpenSettings()
    {
        IsOpen = true;
        settingsPanel.style.display = DisplayStyle.Flex;
    }

    public void BackButton()
    {
        IsOpen = false;
        settingsPanel.style.display = DisplayStyle.None;
        PlayerPrefs.Save();

        if (pauseMenu != null)
        {
            pauseMenu.OnSettingsClosed();
        }
    }

    public void CloseButton()
    {
        IsOpen = false;
        settingsPanel.style.display = DisplayStyle.None;
        PlayerPrefs.Save();

        if (pauseMenu != null)
        {
            pauseMenu.ResumeGame();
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
        if (playerController != null)
            playerController.SetSfxVolume(value / 100f);

        UpdateBarVisual(sfxFill, sfxBarLabel, SFX_PREFIX, value);
    }

    private void OnDestroy()
    {
        if (bgmSlider != null) bgmSlider.UnregisterValueChangedCallback(OnBgmChanged);
        if (sfxSlider != null) sfxSlider.UnregisterValueChangedCallback(OnSfxChanged);
        if (displayModeRadioGroup != null) displayModeRadioGroup.UnregisterValueChangedCallback(OnDisplayModeChanged);
        if (resolutionDropdown != null) resolutionDropdown.UnregisterValueChangedCallback(OnResolutionChanged);
        if (backButton != null) backButton.clicked -= BackButton;
        if (closeButton != null) closeButton.clicked -= CloseButton;
    }
}