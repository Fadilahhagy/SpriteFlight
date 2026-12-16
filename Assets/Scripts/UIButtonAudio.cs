using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[RequireComponent(typeof(AudioSource))]
public class UIButtonAudio : MonoBehaviour
{
    [Header("UI Audio Clips")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip hoverClip;

    [Header("Volume Multiplier")]
    [Range(0f, 1f)][SerializeField] private float clickVolumeScale = 1f;
    [Range(0f, 1f)][SerializeField] private float hoverVolumeScale = 0.5f;

    private UIDocument uiDocument;
    private AudioSource audioSource;

    private readonly List<Button> buttons = new List<Button>();
    private readonly List<RadioButton> radioButtons = new List<RadioButton>();
    private readonly List<DropdownField> dropdowns = new List<DropdownField>();

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null) return;

        VisualElement root = uiDocument.rootVisualElement;

        buttons.Clear();
        buttons.AddRange(root.Query<Button>().ToList());
        foreach (Button btn in buttons)
        {
            btn.clicked += PlayClick;
            btn.RegisterCallback<PointerEnterEvent>(OnPointerEnter);
        }

        radioButtons.Clear();
        radioButtons.AddRange(root.Query<RadioButton>().ToList());
        foreach (RadioButton rb in radioButtons)
        {
            rb.RegisterCallback<ClickEvent>(OnElementClicked);
            rb.RegisterCallback<PointerEnterEvent>(OnPointerEnter);
        }

        dropdowns.Clear();
        dropdowns.AddRange(root.Query<DropdownField>().ToList());
        foreach (DropdownField dd in dropdowns)
        {
            dd.RegisterCallback<ClickEvent>(OnElementClicked);
            dd.RegisterCallback<PointerEnterEvent>(OnPointerEnter);
        }
    }

    private void OnDisable()
    {
        foreach (Button btn in buttons)
        {
            if (btn == null) continue;
            btn.clicked -= PlayClick;
            btn.UnregisterCallback<PointerEnterEvent>(OnPointerEnter);
        }

        foreach (RadioButton rb in radioButtons)
        {
            if (rb == null) continue;
            rb.UnregisterCallback<ClickEvent>(OnElementClicked);
            rb.UnregisterCallback<PointerEnterEvent>(OnPointerEnter);
        }

        foreach (DropdownField dd in dropdowns)
        {
            if (dd == null) continue;
            dd.UnregisterCallback<ClickEvent>(OnElementClicked);
            dd.UnregisterCallback<PointerEnterEvent>(OnPointerEnter);
        }
    }

    private void OnElementClicked(ClickEvent evt) => PlayClick();

    private void OnPointerEnter(PointerEnterEvent evt)
    {
        if (hoverClip == null || audioSource == null) return;

        float sfxVolume = PlayerPrefs.GetInt("SfxVolume", 80) / 100f;
        audioSource.PlayOneShot(hoverClip, sfxVolume * hoverVolumeScale);
    }

    public void PlayClick()
    {
        if (clickClip == null || audioSource == null) return;

        float sfxVolume = PlayerPrefs.GetInt("SfxVolume", 80) / 100f;
        audioSource.PlayOneShot(clickClip, sfxVolume * clickVolumeScale);
    }
}