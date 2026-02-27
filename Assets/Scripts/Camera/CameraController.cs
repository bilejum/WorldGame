using UnityEngine;

/// <summary>
/// 简单相机控制器 - 只包含移动和缩放
/// </summary>
public class CameraController : MonoBehaviour
{
    // 相机移动最大速度
    public float cameraMoveSpeed = 10f;
    // 缩放速度
    public float cameraZoomSpeed = 5f;
    // 最小正交大小(最大缩放)
    public float orthographicSizeMin = 5f;
    public float orthographicSizeMax = 100f;

    private void OnEnable()
    {
        // 订阅地图生成完成事件
        GameEvent.OnGenerateComplete.AddListener(OnMapGenerateComplete);
    }

    private void OnDisable()
    {
        // 取消订阅
        GameEvent.OnGenerateComplete.RemoveListener(OnMapGenerateComplete);
    }

    //相机移动
    private void Update()
    {
        CameraMove();
        CameraZoom();
    }

    /// <summary>
    /// 地图生成完成回调
    /// </summary>
    private void OnMapGenerateComplete()
    {
        InitCamera();
    }

    /// <summary>
    /// 相机移动方法
    /// </summary>
    private void CameraMove()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(moveX, moveY, 0f) * cameraMoveSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);
    }

    /// <summary>
    /// 相机缩放方法
    /// </summary>  
    private void CameraZoom()
    {
        float zoom = Input.GetAxis("Mouse ScrollWheel");
        if (zoom != 0f)
        {
            float orthographicSize = GetComponent<Camera>().orthographicSize;
            orthographicSize -= zoom * cameraZoomSpeed;
            orthographicSize = Mathf.Clamp(orthographicSize, orthographicSizeMin, orthographicSizeMax);
            GetComponent<Camera>().orthographicSize = orthographicSize;
        }
    }

    //相机初始化
    private void InitCamera()
    {
        Vector3 initialPosition = MapManager.Instance.MapData.mapCenter;
        Debug.Log($"MapData: 地图中心点: {MapManager.Instance.MapData.mapCenter}");
        initialPosition.z = -10f;
        transform.position = initialPosition;
    }
}
