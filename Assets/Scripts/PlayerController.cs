using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private float elapsedTime = 0f;
    private float score = 0f;

    public float scoreMultiplier = 10f;
    public float maxSpeed = 7f;
    public float thrustForce = 3f;
    public int highScore = 0;

    public GameObject boosterFlame;
    public UIDocument uiDocument;
    private Label scoreText;
    private Label highScoreText;
    private Button restartButton;

    public GameObject explosionEffect;
    public AudioClip boostSfx;
    public AudioClip explodeSfx;

    Rigidbody2D rb;
    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");

        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;

        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score:" + highScore;

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateScore();
        MovePlayer();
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
        if (Mouse.current.rightButton.isPressed)
        {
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

        if (rb.linearVelocity.sqrMagnitude > 0.01f) 
        {
            rb.AddForce(rb.linearVelocity.normalized * 0.6f * Time.deltaTime, ForceMode2D.Impulse);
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

    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();

        Destroy(gameObject);
        Instantiate(explosionEffect, transform.position, transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;
    }

    void ReloadScene() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}