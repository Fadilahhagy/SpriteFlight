using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private AudioSource bgmAudioSource;

    [Header("Glitch Title Effect (#GameLabel)")]
    [SerializeField] private float minGlitchInterval = 2.0f;
    [SerializeField] private float maxGlitchInterval = 4.2f;
    [SerializeField] private float glitchDuration = 0.28f;
    [SerializeField] private float maxJitterX = 10f;

    private string originalTitle;
    private Coroutine glitchCoroutine;
    private const string GLITCH_CHARS = "#$%&@01/\\XZ_<>";

    private VisualElement settingsPanel;
    private Label gameLabel;
    private Label versionLabel;

    private Button startGameButton;
    private Button settingButton;
    private Button backButton;
    private Button closeButton;
    private Button exitButton;
    private RadioButtonGroup displayModeRadioGroup;
    private DropdownField resolutionDropdown;

    private SliderInt bgmSlider;
    private SliderInt sfxSlider;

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

        versionLabel = root.Q<Label>("VersionLabel");
        gameLabel = root.Q<Label>("GameLabel") ?? root.Q<Label>("MenuLabel");
        startGameButton = root.Q<Button>("StartButton") ?? root.Q<Button>("StartLabel");
        settingButton = root.Q<Button>("SettingButton") ?? root.Q<Button>("SettingLabel");
        exitButton = root.Q<Button>("ExitButton") ?? root.Q<Button>("ExitLabel");
        settingsPanel = root.Q<VisualElement>("SettingsPanel");

        if (settingsPanel != null)
        {
            settingsPanel.style.display = DisplayStyle.None;
            backButton = settingsPanel.Q<Button>("BackButton") ?? root.Q<Button>("BackButton");
            closeButton = settingsPanel.Q<Button>("CloseButton") ?? root.Q<Button>("CloseButton");
        }
        else
        {
            backButton = root.Q<Button>("BackButton");
            closeButton = root.Q<Button>("CloseButton");
        }

        bgmSlider = root.Q<SliderInt>("BgmSlider");
        sfxSlider = root.Q<SliderInt>("SfxSlider");
        displayModeRadioGroup = root.Q<RadioButtonGroup>("DisplayModeRadioGroup") ?? root.Q<RadioButtonGroup>("DisplayModeGroup");
        resolutionDropdown = root.Q<DropdownField>("ResolutionDropdown");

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

#if UNITY_WEBGL
        if (displayModeRadioGroup != null)
            displayModeRadioGroup.style.display = DisplayStyle.None;

        if (resolutionDropdown != null)
            resolutionDropdown.style.display = DisplayStyle.None;
#else
        SetupDisplaySettings();
#endif

        if (startGameButton != null) startGameButton.clicked += StartGame;
        if (settingButton != null) settingButton.clicked += OpenSettings;
        if (backButton != null) backButton.clicked += CloseSettings;
        if (closeButton != null) closeButton.clicked += CloseSettings;
        if (exitButton != null)
        {
#if UNITY_WEBGL
            exitButton.style.display = DisplayStyle.None;
#else
            exitButton.clicked += ExitGame;
#endif
        }

        if (gameLabel != null)
        {
            originalTitle = string.IsNullOrEmpty(gameLabel.text) ? "SPACE EVADER" : gameLabel.text;
            ResetTitleVisual();
            glitchCoroutine = StartCoroutine(GlitchTitleRoutine());
        }

        if (versionLabel != null)
        {
            versionLabel.text = $"v{Application.version}";
        }
    }


    void Update()
    {
        if (settingsPanel != null && settingsPanel.style.display == DisplayStyle.Flex)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseSettings();
            }
        }
    }

    private IEnumerator GlitchTitleRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minGlitchInterval, maxGlitchInterval);
            yield return new WaitForSecondsRealtime(waitTime);

            if (gameLabel == null || gameLabel.style.display == DisplayStyle.None)
                continue;

            float elapsed = 0f;
            while (elapsed < glitchDuration)
            {
                if (gameLabel.style.display == DisplayStyle.None) break;

                float step = Random.Range(0.025f, 0.055f);
                elapsed += step;

                float offsetX = Random.Range(-maxJitterX, maxJitterX);
                float offsetY = Random.Range(-2.5f, 2.5f);
                float tiltAngle = Random.Range(-1.8f, 1.8f);

                gameLabel.style.translate = new StyleTranslate(new Translate(offsetX, offsetY));
                gameLabel.style.rotate = new StyleRotate(new Rotate(Angle.Degrees(tiltAngle)));

                bool isCyanPhase = Random.value > 0.5f;
                Color glitchShadowColor = isCyanPhase
                    ? new Color(0f, 0.95f, 1f, 0.95f)     // Neon Cyan
                    : new Color(1f, 0.08f, 0.42f, 0.95f); // Neon Magenta

                float shadowOffsetX = isCyanPhase ? Random.Range(-7f, -3f) : Random.Range(3f, 7f);
                gameLabel.style.textShadow = new StyleTextShadow(new TextShadow
                {
                    offset = new Vector2(shadowOffsetX, Random.Range(-2f, 2f)),
                    blurRadius = 0f,
                    color = glitchShadowColor
                });

                gameLabel.text = ScrambleText(originalTitle, Random.Range(1, 4));

                gameLabel.style.opacity = Random.Range(0.65f, 1f);

                yield return new WaitForSecondsRealtime(step);
            }

            ResetTitleVisual();
        }
    }

    private string ScrambleText(string source, int charCount)
    {
        if (string.IsNullOrEmpty(source)) return source;

        char[] chars = source.ToCharArray();
        for (int i = 0; i < charCount; i++)
        {
            int idx = Random.Range(0, chars.Length);
            if (chars[idx] == ' ') continue;

            chars[idx] = GLITCH_CHARS[Random.Range(0, GLITCH_CHARS.Length)];
        }
        return new string(chars);
    }

    private void ResetTitleVisual()
    {
        if (gameLabel == null) return;

        gameLabel.text = originalTitle;
        gameLabel.style.translate = new StyleTranslate(new Translate(0f, 0f));
        gameLabel.style.rotate = new StyleRotate(new Rotate(Angle.Degrees(0f)));
        gameLabel.style.opacity = 1f;

        gameLabel.style.textShadow = new StyleTextShadow(new TextShadow
        {
            offset = new Vector2(2f, 2f),
            blurRadius = 4f,
            color = new Color(0.25f, 0.45f, 1f, 0.65f)
        });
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
            : PlayerPrefs.GetInt("ResolutionIndex", 1);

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

        if (gameLabel != null) gameLabel.style.display = display;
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
        ResetTitleVisual();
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
        if (displayModeRadioGroup != null) displayModeRadioGroup.UnregisterValueChangedCallback(OnDisplayModeChanged);
        if (resolutionDropdown != null) resolutionDropdown.UnregisterValueChangedCallback(OnResolutionChanged);
        if (startGameButton != null) startGameButton.clicked -= StartGame;
        if (settingButton != null) settingButton.clicked -= OpenSettings;
        if (backButton != null) backButton.clicked -= CloseSettings;
        if (closeButton != null) closeButton.clicked -= CloseSettings;
        if (exitButton != null) exitButton.clicked -= ExitGame;
        if (glitchCoroutine != null)
            StopCoroutine(glitchCoroutine);
    }
}