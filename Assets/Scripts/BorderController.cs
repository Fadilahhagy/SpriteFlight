using UnityEngine;

public class BorderController : MonoBehaviour
{
    [SerializeField] private Transform borderTop;
    [SerializeField] private Transform borderBottom;
    [SerializeField] private Transform borderLeft;
    [SerializeField] private Transform borderRight;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(collision.gameObject);
    }
}
