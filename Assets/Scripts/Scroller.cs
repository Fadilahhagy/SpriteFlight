using UnityEngine;

public class Scroller : MonoBehaviour
{
    [SerializeField] private float _x, _y = 0.03f;
    private Renderer _renderer;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    void Update()
    {
        if (TimeStopController.IsTimeStopped) return;
        _renderer.material.mainTextureOffset += new Vector2(_x, _y) * Time.deltaTime;
    }
}