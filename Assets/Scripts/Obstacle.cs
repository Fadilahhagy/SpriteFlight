using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;

public class Obstacle : MonoBehaviour
{
    public float maxSpinSpeed = 10f;
    public float minSize = 3.0f;
    public float maxSize = 6.0f;
    public float minSpeed = 100f;
    public float maxSpeed = 300f;
    public float maxBounceVelocity = 15f;
    private float defaultAnimSpeed = 1f;

    [Header("Effects & Audio")]
    public GameObject bounceEffectPrefab;
    public AudioClip bounceSfx;
    public AudioMixerGroup sfxMixerGroup;
    [Range(0f, 1f)] public float bounceVolume = 0.4f;

    private Rigidbody2D rb;
    private Vector3 startPos;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            defaultAnimSpeed = animator.speed;
        }

        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();

        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);
        
        // Bigger planet are slower
        float sizeRatio = Mathf.InverseLerp(minSize, maxSize, randomSize);
        float randomSpeed = Mathf.Lerp(minSpeed, maxSpeed, sizeRatio);

        LaunchObstacle();
    }

    private void Update()
    {
        if (animator != null) 
        {
            animator.speed = TimeStopController.IsTimeStopped ? 0f : defaultAnimSpeed;
        }

        if (TimeStopController.IsTimeStopped) return;
    }

    private void PlayBounceEffect(AudioClip clip)
    {
        if (clip == null) return;

        GameObject sfxObj = new GameObject("BounceSFX");
        AudioSource src = sfxObj.AddComponent<AudioSource>();
        src.clip = clip;
        src.spatialBlend = 0f;

        if (sfxMixerGroup != null)
        {
            src.outputAudioMixerGroup = sfxMixerGroup;
            src.volume = bounceVolume;
        }
        else
        {
            float savedSfx = PlayerPrefs.GetInt("SfxVolume", 80) / 100f;
            src.volume = bounceVolume * savedSfx;
        }

        src.Play();
        Destroy(sfxObj, clip.length);
    }

    void LaunchObstacle()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        rb.AddForce(randomDirection * 100);

        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddTorque(randomTorque);
    }

    public void ResetObstacle() 
    {
        transform.position = startPos;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        LaunchObstacle();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 contactPoint = collision.GetContact(0).point;

        if (bounceEffectPrefab != null)
        {
            GameObject bounceEffect = Instantiate(bounceEffectPrefab, contactPoint, Quaternion.identity);
            Destroy(bounceEffect, 1f);
        }

        // Abaikan suara bounce jika menabrak Player, dan putar 1x saja jika 2 Obstacle bertabrakan
        if (!collision.gameObject.TryGetComponent<PlayerController>(out _))
        {
            bool isOtherObstacle = collision.gameObject.TryGetComponent<Obstacle>(out _);
            if (!isOtherObstacle || gameObject.GetInstanceID() < collision.gameObject.GetInstanceID())
            {
                PlayBounceEffect(bounceSfx);
            }
        }

        rb.AddForce(rb.linearVelocity.normalized * 0.5f, ForceMode2D.Impulse);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxBounceVelocity);
    }

}
