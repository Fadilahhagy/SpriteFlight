using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeStopController : MonoBehaviour
{
    public static bool IsTimeStopped { get; private set; } = false;

    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Material zaWarudoMaterial;

    [Header("Timing Settings")]
    [SerializeField] private float stopDuration = 3.5f;
    [SerializeField] private float cooldownDuration = 12f;
    [SerializeField] private float expandDuration = 1f;
    [SerializeField] private float shrinkDuration = 1f;
    [SerializeField] private float maxRadius = 2.8f;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioClip timeStopClip;
    [SerializeField] private AudioClip timeResumeClip;

    private PauseMenu pauseMenu;

    private float cooldownTimer = 0f;
    private Coroutine activeRoutine;
    private Coroutine radiusRoutine;

    private static readonly int PlayerPosID = Shader.PropertyToID("_PlayerPos");
    private static readonly int RadiusID = Shader.PropertyToID("_Radius");

    private readonly Dictionary<Rigidbody2D, (Vector2 vel, float angVel)> frozenBodies
        = new Dictionary<Rigidbody2D, (Vector2, float)>();

    public float CooldownRemaining => cooldownTimer;
    public float CooldownProgress => cooldownDuration > 0f ? 1f - (cooldownTimer / cooldownDuration) : 1f;
    public bool IsReady => !IsTimeStopped && cooldownTimer <= 0f
        && cooldownTimer <= 0f
        && (pauseMenu == null || !pauseMenu.IsGameOver)
        && playerTransform != null
        && playerTransform.gameObject.activeInHierarchy;

    private void Awake()
    {
        IsTimeStopped = false;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (playerTransform == null)
        {
            PlayerController pc = FindFirstObjectByType<PlayerController>();
            pauseMenu = FindFirstObjectByType<PauseMenu>();
            if (pc != null) playerTransform = pc.transform;
        }

        ResetShaderEffect();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        bool isGameOver = pauseMenu != null && pauseMenu.IsGameOver;
        bool playerAlive = playerTransform != null && playerTransform.gameObject.activeInHierarchy;

        if (IsTimeStopped && (isGameOver || !playerAlive))
        {
            ResetTimeStop();
            return;
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer < 0f) cooldownTimer = 0f;
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && IsReady)
        {
            Debug.Log($"[TimeStop] E ditekan | gameOver={isGameOver} | playerAlive={playerAlive} | isReady={IsReady}");

            if (isGameOver || !playerAlive || !IsReady) return;

            ActivateTimeStop();
        }
    }

    public void ActivateTimeStop()
    {
        if (!IsReady) return;

        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(TimeStopRoutine());
    }

    private IEnumerator TimeStopRoutine()
    {
        IsTimeStopped = true;
        cooldownTimer = cooldownDuration;

        float sfxVol = PlayerPrefs.GetInt("SfxVolume", 80) / 100f;
        if (sfxAudioSource != null && timeStopClip != null)
            sfxAudioSource.PlayOneShot(timeStopClip, sfxVol);

        float originalBgmPitch = 1f;
        if (bgmAudioSource != null)
        {
            originalBgmPitch = bgmAudioSource.pitch;
            bgmAudioSource.pitch = 0.2f;
        }

        FreezeAllObstacles();

        radiusRoutine = StartCoroutine(AnimateShockwaveRadius(0f, maxRadius, expandDuration));
        yield return radiusRoutine;

        float remainingHold = Mathf.Max(0f, stopDuration - expandDuration);
        float elapsed = 0f;
        while (elapsed < remainingHold)
        {
            if (Time.timeScale > 0f)
            {
                elapsed += Time.deltaTime;
                KeepNewObstaclesFrozen();
                UpdatePlayerViewportPos();
            }
            yield return null;
        }

        if (sfxAudioSource != null && timeResumeClip != null)
            sfxAudioSource.PlayOneShot(timeResumeClip, sfxVol);

        radiusRoutine = StartCoroutine(AnimateShockwaveRadius(maxRadius, 0f, shrinkDuration));
        yield return radiusRoutine;

        if (bgmAudioSource != null)
            bgmAudioSource.pitch = originalBgmPitch;

        ResetShaderEffect();
        UnfreezeAllObstacles();

        IsTimeStopped = false;
        activeRoutine = null;
    }

    private IEnumerator AnimateShockwaveRadius(float fromRadius, float toRadius, float duration)
    {
        if (zaWarudoMaterial == null || duration <= 0f)
        {
            if (zaWarudoMaterial != null) zaWarudoMaterial.SetFloat(RadiusID, toRadius);
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            if (Time.timeScale > 0f)
            {
                t += Time.deltaTime;
                KeepNewObstaclesFrozen();
                UpdatePlayerViewportPos();

                float progress = Mathf.Clamp01(t / duration);
                float eased = 1f - (1f - progress) * (1f - progress);
                zaWarudoMaterial.SetFloat(RadiusID, Mathf.Lerp(fromRadius, toRadius, eased));
            }
            yield return null;
        }

        zaWarudoMaterial.SetFloat(RadiusID, toRadius);
    }

    private void UpdatePlayerViewportPos()
    {
        if (zaWarudoMaterial == null || playerTransform == null || mainCamera == null) return;

        Vector3 vp = mainCamera.WorldToViewportPoint(playerTransform.position);
        zaWarudoMaterial.SetVector(PlayerPosID, new Vector2(vp.x, vp.y));
    }

    private void FreezeAllObstacles()
    {
        frozenBodies.Clear();
        foreach (Obstacle obs in FindObjectsByType<Obstacle>(FindObjectsSortMode.None))
        {
            Rigidbody2D rb = obs.GetComponent<Rigidbody2D>();
            if (rb != null && !frozenBodies.ContainsKey(rb))
            {
                frozenBodies.Add(rb, (rb.linearVelocity, rb.angularVelocity));
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }

    private void KeepNewObstaclesFrozen()
    {
        foreach (Obstacle obs in FindObjectsByType<Obstacle>(FindObjectsSortMode.None))
        {
            Rigidbody2D rb = obs.GetComponent<Rigidbody2D>();
            if (rb != null && !frozenBodies.ContainsKey(rb))
            {
                frozenBodies.Add(rb, (rb.linearVelocity, rb.angularVelocity));
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }

    private void UnfreezeAllObstacles()
    {
        foreach (var entry in frozenBodies)
        {
            if (entry.Key != null)
            {
                entry.Key.linearVelocity = entry.Value.vel;
                entry.Key.angularVelocity = entry.Value.angVel;
            }
        }
        frozenBodies.Clear();
    }

    private void ResetShaderEffect()
    {
        if (zaWarudoMaterial != null)
        {
            zaWarudoMaterial.SetFloat(RadiusID, 0f);
            zaWarudoMaterial.SetVector(PlayerPosID, new Vector2(0.5f, 0.5f));
        }
    }

    public void ResetTimeStop()
    {
        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
            activeRoutine = null;
        }
        if (radiusRoutine != null)
        {
            StopCoroutine (radiusRoutine);
            radiusRoutine = null;
        }

        IsTimeStopped = false;
        cooldownTimer = 0f;
        frozenBodies.Clear();
        ResetShaderEffect();

        if (bgmAudioSource != null)
            bgmAudioSource.pitch = 1f;
    }

    private void OnDestroy()
    {
        IsTimeStopped = false;
        ResetShaderEffect();
    }
}