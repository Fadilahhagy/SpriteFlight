using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PauseMenu pauseMenu;

    [Header("Score & UI")]
    public float scoreMultiplier = 10f;
    public int highScore = 0;
    public UIDocument uiDocument;
    private Label scoreText;
    private Label highScoreText;
    private float elapsedTime = 0f;
    private float score = 0f;

    [Header("Movement & Boost")]
    public float thrustForce = 4f;
    public float maxSpeed = 8f;
    public float boostThrustForce = 8f;
    public float brakeForce = 2.5f;
    public float boostMaxSpeed = 14f;
    [SerializeField] private float glideForce = 0.5f;

    [Header("Effects & Audio")]
    public GameObject boosterFlame;
    public GameObject explosionEffect;
    public GameObject borderObject;
    [Range(0f, 1f)] public float engineVolume = 0.4f;
    public AudioClip engineSfx;
    [Range(0f, 1f)] public float boostVolume = 0.5f;
    public AudioClip boostSfx;
    [Range(0f, 1f)] public float explodeVolume = 0.5f;
    public AudioClip explodeSfx;
    private float currentSfxVolume;

    [HideInInspector] public Vector3 startPos;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private AudioSource engineAudioSource;
    private AudioSource boostAudioSource;
    public  AudioMixerGroup sfxMixerGroup;

    private bool isBoosting = false;
    private bool isBraking = false;

    void Start()
    {
        pauseMenu = FindFirstObjectByType<PauseMenu>();

        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        startPos = transform.position;

        engineAudioSource = GetComponent<AudioSource>();
        if (engineAudioSource == null) engineAudioSource = gameObject.AddComponent<AudioSource>();
        engineAudioSource.clip = engineSfx;
        engineAudioSource.loop = true;

        boostAudioSource = gameObject.AddComponent<AudioSource>();
        boostAudioSource.clip = boostSfx;
        boostAudioSource.playOnAwake = false;

        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");

        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore;

        SetSfxVolume(PlayerPrefs.GetInt("SfxVolume", 100) / 100f);
    }

    void Update()
    {
        UpdateScore();
        MovePlayer();
        BoostPlayer();
        BrakeForce();
        ApplyPhysics();
        BlinkText(highScoreText, 2f);
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        scoreText.text = "Score: " + score;

        if (score > highScore)
        {
            highScore = Mathf.FloorToInt(score);
            highScoreText.text = "High Score: " + highScore;
        }
    }

    void MovePlayer()
    {
        if (Time.timeScale == 0f)
        {
            if (engineAudioSource.isPlaying) engineAudioSource.Pause();
            return;
        }

        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {

            if (!isBoosting) 
            {
                if (!engineAudioSource.isPlaying && engineSfx != null)
                {
                    engineAudioSource.UnPause();
                    if (!engineAudioSource.isPlaying) engineAudioSource.Play();
                }
            }
            else
            {
                if (engineAudioSource.isPlaying) engineAudioSource.Stop();
            }

            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = ((Vector2)mousePos - (Vector2)transform.position).normalized;

            transform.up = direction;
            rb.AddForce(direction * thrustForce);
        }
        else
        {
            if (engineAudioSource.isPlaying) engineAudioSource.Stop();
        }
    }

    void BoostPlayer()
    {
        if (Time.timeScale == 0f)
        {
            if (boostAudioSource.isPlaying) boostAudioSource.Pause();
            return;
        }

        if (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed)
        {
            isBoosting = true;

            if (engineAudioSource.isPlaying) engineAudioSource.Stop();
            if (!boosterFlame.activeSelf) boosterFlame.SetActive(true);

            if (!boostAudioSource.isPlaying && boostSfx != null)
            {
                boostAudioSource.UnPause();
                if (!boostAudioSource.isPlaying) boostAudioSource.Play();
            }

            if (boostAudioSource.time >= 9.0f)
            {
                boostAudioSource.time = 2.5f;
            }

            rb.AddForce((Vector2)transform.up * boostThrustForce);
        }
        else
        {
            isBoosting = false;

            if (boosterFlame.activeSelf) boosterFlame.SetActive(false);
            if (boostAudioSource.isPlaying) boostAudioSource.Stop();
        }
    }

    void BrakeForce()
    {
        if (Time.timeScale == 0f) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
        {
            isBraking = true;

            if (rb.linearVelocity.sqrMagnitude > 0.05f)
            {
                rb.AddForce(-rb.linearVelocity.normalized * brakeForce);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
        else 
        {
            isBraking = false;
        }
    }

    void ApplyPhysics()
    {
        if (Time.timeScale == 0f) return;

        if (!isBraking && rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            rb.AddForce(rb.linearVelocity.normalized * glideForce * Time.deltaTime, ForceMode2D.Impulse);
        }

        float currentMaxSpeed = isBoosting ? boostMaxSpeed : maxSpeed;
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, currentMaxSpeed);
    }

    private void PlayExplosion2D(AudioClip clip)
    {
        if (clip == null || currentSfxVolume <= 0f) return;

        GameObject sfxObj = new GameObject("ExplosionSFX");
        AudioSource src = sfxObj.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;

        if (sfxMixerGroup != null)
            src.outputAudioMixerGroup = sfxMixerGroup;

        src.volume = explodeVolume * currentSfxVolume;
        src.Play();
        Destroy(sfxObj, clip.length);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionEffect, transform.position, transform.rotation);

        PlayExplosion2D(explodeSfx);

        if (borderObject != null) 
            borderObject.SetActive(false);

        if(pauseMenu != null)
            pauseMenu.ShowGameOver();

        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();

        gameObject.SetActive(false);
    }

    public void SetSfxVolume(float volume)
    {
        currentSfxVolume = Mathf.Clamp01(volume);

        if (engineAudioSource != null)
            engineAudioSource.volume = engineVolume * currentSfxVolume;

        if (boostAudioSource != null)
            boostAudioSource.volume = boostVolume * currentSfxVolume;
    }

    public static void BlinkText(VisualElement targetText, float speed)
    {
        float alpha = Mathf.PingPong(Time.unscaledTime * speed, 1f);
        targetText.style.color = new Color(1f, 1f, 1f, alpha);
    }

    public void ResetPlayer()
    {
        if (borderObject != null) borderObject.SetActive(true);

        isBoosting = false;
        gameObject.SetActive(true);
        transform.position = startPos;
        transform.rotation = Quaternion.identity;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        elapsedTime = 0f;
        if (scoreText != null) scoreText.text = "Score: 0";
        if (boosterFlame != null) boosterFlame.SetActive(false);
    }
}