using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [SerializeField] PauseMenu pauseMenu;
    private float elapsedTime = 0f;
    private float score = 0f;

    public float scoreMultiplier = 10f;
    public float maxSpeed = 8f;
    public float thrustForce = 4f;
    public int highScore = 0;

    public Vector3 startPos;

    public GameObject boosterFlame;
    public UIDocument uiDocument;
    private Label scoreText;
    private Label highScoreText;

    public GameObject explosionEffect;
    public AudioClip boostSfx;
    public AudioClip explodeSfx;
    public GameObject borderObject;

    Rigidbody2D rb;
    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");

        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score:" + highScore;

        audioSource = GetComponent<AudioSource>();

        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateScore();
        MovePlayer();
        BlinkText(highScoreText, 2f);
    }

    void UpdateScore() {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        Debug.Log("Score : " + score);
        scoreText.text = "Score: " + score;

        if (score > highScore) {
            highScore = Mathf.FloorToInt(score);
            highScoreText.text = "High Score: " + highScore;
        }

    }

    void MovePlayer() {

        if (Time.timeScale == 0f)
        {
            if (audioSource.isPlaying) audioSource.Stop();
            return;
        }

        if (Mouse.current != null)
        {
            if (Mouse.current.rightButton.isPressed)
            {
                if (!boosterFlame.activeSelf) boosterFlame.SetActive(true);
                if (!audioSource.isPlaying)
                {
                    audioSource.UnPause();
                    if (!audioSource.isPlaying) audioSource.Play();
                }

                // Calculate mouse direction
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
                Vector2 direction = (mousePos - transform.position).normalized;

                // Move player in direction of mouse
                transform.up = direction;
                rb.AddForce(direction * thrustForce);

                if (rb.linearVelocity.magnitude > maxSpeed)
                {
                    rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
                }

                if (audioSource.time >= 9.0f)
                {
                    audioSource.time = 2.5f;
                }
            }
            else 
            {
                if (boosterFlame.activeSelf) boosterFlame.SetActive(false);
                if (audioSource.isPlaying) audioSource.Stop();
            }

            if (rb.linearVelocity.sqrMagnitude > 0.01f)
            {
                rb.AddForce(rb.linearVelocity.normalized * 0.8f * Time.deltaTime, ForceMode2D.Impulse);
            }

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                boosterFlame.SetActive(true);
                audioSource.Play();
            }
            else if (Mouse.current.rightButton.wasReleasedThisFrame)
            {
                boosterFlame.SetActive(false);
                audioSource.Stop();
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (borderObject != null) borderObject.SetActive(false);

        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();

        Instantiate(explosionEffect, transform.position, transform.rotation);
        gameObject.SetActive(false);
        pauseMenu.ShowGameOver();
    }

    public static void BlinkText(VisualElement targetText, float speed) 
    {
        float alpha = Mathf.PingPong(Time.unscaledTime * speed, 1f);
        targetText.style.color = new Color(1f, 1f, 1f, alpha);
    }


    public void ResetPlayer()
    {
        if (borderObject != null) borderObject.SetActive(true);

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