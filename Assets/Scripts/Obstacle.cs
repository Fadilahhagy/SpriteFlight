using Unity.VisualScripting;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float maxSpinSpeed = 10f;
    public float minSize = 3.0f;
    public float maxSize = 6.0f;
    public float minSpeed = 100f;
    public float maxSpeed = 300f;
    public float maxBounceVelocity = 15f;
    
    public GameObject bounceEffectPrefab;

    Rigidbody2D rb;
    private Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();

        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);
        
        // Bigger planet are slower
        float sizeRatio = Mathf.InverseLerp(minSize, maxSize, randomSize);
        float randomSpeed = Mathf.Lerp(minSpeed, maxSpeed, sizeRatio);

        LaunchObstacle();
    }

    // Update is called once per frame
    void Update()
    {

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
        GameObject bounceEffect = Instantiate(bounceEffectPrefab, contactPoint, Quaternion.identity);

        Destroy(bounceEffect, 1f);

        rb.AddForce(rb.linearVelocity.normalized * 0.5f, ForceMode2D.Impulse);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxBounceVelocity);

    }

}
