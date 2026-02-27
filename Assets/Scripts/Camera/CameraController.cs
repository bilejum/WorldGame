using UnityEngine;

/// <summary>
/// 简单相机控制器 - 只包含移动和缩放
/// </summary>
public class CameraController : MonoBehaviour
{
    // 相机移动速度
    public float moveSpeed = 10f;
    // 缩放速度
    public float zoomSpeed = 5f;
    // 最小正交大小(最大缩放)
    public float minZoom = 5f;
    public float maxZoom = 100f;

    // 平滑移动速度
    public float smoothTime = 0.1f;
    // 平滑缩放速度
    public float smoothZoomTime = 0.1f;

    // 目标位置
    private Vector3 targetPosition;
    // 目标缩放值
    private float targetZoom;
    // 当前移动速度
    private Vector3 currentVelocity;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        
      
        // 订阅事件
        GameEvent.OnGenerateComplete.AddListener(OnMapGenerateComplete);
        
        // 初始化目标值
        targetPosition = transform.position;
        targetZoom = cam.orthographicSize;
        
        // 检查地图是否已生成
        if (MapManager.Instance != null && 
            MapManager.Instance.MapData != null && 
            MapManager.Instance.MapData.mapWidth > 0)
        {
            InitCamera();
        }
    }

    private void OnDestroy()
    {
        GameEvent.OnGenerateComplete.RemoveListener(OnMapGenerateComplete);
    }

    private void Update()
    {
        HandleInput();
        SmoothMove();
        SmoothZoom();
    }

    /// <summary>
    /// 处理输入
    /// </summary>
    private void HandleInput()
    {
        // 键盘移动
        float h = 0f;
        float v = 0f;
        
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;

        if (h != 0f || v != 0f)
        {
            float speed = moveSpeed * cam.orthographicSize * 0.01f;
            targetPosition += new Vector3(h, v, 0f) * speed;
        }

        // 鼠标拖动移动
        if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
        {
            float mouseH = -Input.GetAxis("Mouse X");
            float mouseV = -Input.GetAxis("Mouse Y");
            float dragSpeed = cam.orthographicSize * 0.005f;
            targetPosition += new Vector3(mouseH, mouseV, 0f) * dragSpeed;
        }

        // 滚轮缩放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            targetZoom -= scroll * zoomSpeed * 5f;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }
    }

    /// <summary>
    /// 平滑移动
    /// </summary>
    private void SmoothMove()
    {
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
    }

    /// <summary>
    /// 平滑缩放
    /// </summary>
    private void SmoothZoom()
    {
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, smoothZoomTime);
    }

    /// <summary>
    /// 地图生成完成回调
    /// </summary>
    private void OnMapGenerateComplete()
    {
        InitCamera();
    }

    /// <summary>
    /// 初始化相机
    /// </summary>
    private void InitCamera()
    {
        Vector3 center = MapManager.Instance.MapData.mapCenter;
        Debug.Log($"MapData: 地图中心点: {center}");
        targetPosition = new Vector3(center.x, center.y, -10f);
        transform.position = targetPosition;
    }
}
