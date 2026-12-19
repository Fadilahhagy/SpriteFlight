using UnityEngine;

public class ViewPortFrameSync : MonoBehaviour
{
    [SerializeField] private Transform topWall;
    [SerializeField] private Transform botWall;
    [SerializeField] private Transform leftWall;
    [SerializeField] private Transform rightWall;
    [SerializeField] private Transform background;

    [SerializeField] private float wallThickness = 1f;
    [SerializeField] private float insetPadding = 0.15f;

    private Camera cam;
    private int lastW, lastH;

    private Vector3 bgBaseScale;
    private Vector2 bgBaseWorldSize;

    private void Awake()
    {
        cam = Camera.main;

        if (background != null)
        {
            bgBaseScale = background.localScale;
            Vector2 rawSize = Vector2.zero;

            if (background.TryGetComponent<SpriteRenderer>(out var sr) && sr.sprite != null)
                rawSize = sr.sprite.bounds.size;
            else if (background.TryGetComponent<MeshFilter>(out var mf) && mf.sharedMesh != null)
                rawSize = mf.sharedMesh.bounds.size;

            bgBaseWorldSize = new Vector2(
                Mathf.Abs(rawSize.x * bgBaseScale.x),
                Mathf.Abs(rawSize.y * bgBaseScale.y)
            );
        }

        Sync();
    }


    void Update()
    {
        if(Screen.width !=  lastW || Screen.height != lastH)
            Sync();
    }

    private void Sync()
    {
        if (cam == null) return;
        lastW = Screen.width;
        lastH = Screen.height;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float innerH = halfH - insetPadding;
        float innerW = halfW - insetPadding;

        if (topWall)
        {
            topWall.localRotation = Quaternion.identity;
            topWall.position = new Vector3(0f, innerH + wallThickness * 0.5f, 0f);
            topWall.localScale = new Vector3(halfW * 2.2f, wallThickness, 1f);
        }
        if (botWall)
        {
            botWall.localRotation = Quaternion.identity;
            botWall.position = new Vector3(0f, -innerH - wallThickness * 0.5f, 0f);
            botWall.localScale = new Vector3(halfW * 2.2f, wallThickness, 1f);
        }
        if (leftWall)
        {
            leftWall.localRotation = Quaternion.identity;
            leftWall.position = new Vector3(-innerW - wallThickness * 0.5f, 0f, 0f);
            leftWall.localScale = new Vector3(wallThickness, halfH * 2.2f, 1f);
        }
        if (rightWall)
        {
            rightWall.localRotation = Quaternion.identity;
            rightWall.position = new Vector3(innerW + wallThickness * 0.5f, 0f, 0f);
            rightWall.localScale = new Vector3(wallThickness, halfH * 2.2f, 1f);
        }

        if (background != null && bgBaseWorldSize.x > 0f && bgBaseWorldSize.y > 0f)
        {
            float factor = Mathf.Max((halfW * 2f) / bgBaseWorldSize.x, (halfH * 2f) / bgBaseWorldSize.y);
            background.localScale = new Vector3(bgBaseScale.x * factor, bgBaseScale.y * factor, bgBaseScale.z);
        }

    }
}
