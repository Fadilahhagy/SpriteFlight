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
    private Button backButton;
    private Button closeButton;

    private VisualElement bgmFill;
    private VisualElement sfxFill;
    private Label bgmBarLabel;
    private Label sfxBarLabel;

    private const string BGM_PREFIX = "BGM Volume ";
    private const string SFX_PREFIX = "SFX Volume ";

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

        bgmSlider   = root.Q<SliderInt>("BgmSlider");
        sfxSlider   = root.Q<SliderInt>("SfxSlider");
        backButton  = root.Q<Button>("BackButton");
        if (settingsPanel != null)
            closeButton = settingsPanel.Q<Button>("CloseButton");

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
        backButton.clicked += BackButton;
        closeButton.clicked += CloseButton;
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
        if (bgmSlider   != null) bgmSlider.UnregisterValueChangedCallback(OnBgmChanged);
        if (sfxSlider   != null) sfxSlider.UnregisterValueChangedCallback(OnSfxChanged);
        if (backButton  != null) backButton.clicked -= BackButton;
        if (closeButton != null) closeButton.clicked -= CloseButton;
    }
}