using UnityEngine;
using UnityEngine.InputSystem;

public class FollowPlayerAdvanced : MonoBehaviour
{
    [Header("目标设置")]
    public Transform target;            // 玩家物体
    public Vector3 offset = new Vector3(0, 2, -5); // 初始偏移

    [Header("平滑设置")]
    public float smoothTime = 0.2f;
    private Vector3 _currentVelocity = Vector3.zero;

    [Header("旋转设置")]
    public float rotationSpeed = 5f;
    private float _currentYaw = 0f;    // 左右旋转角度

    [Header("缩放设置")]
    public float zoomSpeed = 2f;
    public float minDistance = 2f;     // 最近距离
    public float maxDistance = 10f;    // 最远距离
    private float _currentDistance;    // 当前距离

    void Start()
    {
        // 初始化距离
        _currentDistance = offset.magnitude;
        // 初始化角度
        _currentYaw = transform.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleRotation();
        HandleZoom();
        UpdatePosition();
    }

    // 1. 处理旋转（按住鼠标右键时旋转）
    void HandleRotation()
    {
        if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;
        if (Mouse.current.rightButton.isPressed)
        {
            float mouseX = Mouse.current.delta.x.ReadValue();
            _currentYaw += mouseX * rotationSpeed * Time.deltaTime;
        }
    }

    // 2. 处理缩放（滚轮控制）
    void HandleZoom()
    {
        float scroll = Mouse.current.scroll.y.ReadValue();
        if (scroll != 0)
        {
            // 滚轮向上是正值（放大），向下是负值（缩小）
            _currentDistance -= (scroll * 0.01f) * zoomSpeed;
            _currentDistance = Mathf.Clamp(_currentDistance, minDistance, maxDistance);
        }
    }

    // 3. 计算并更新位置
    void UpdatePosition()
    {
        // 根据旋转角度计算方向
        Quaternion rotation = Quaternion.Euler(0, _currentYaw, 0);

        // 计算新的偏移量：方向 * 长度
        // 我们保持原始 offset 的高度比例，但长度由 _currentDistance 控制
        Vector3 direction = new Vector3(0, offset.y, -1).normalized;
        Vector3 scaledOffset = rotation * (direction * _currentDistance);

        Vector3 targetPosition = target.position + scaledOffset;

        // 平滑移动
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _currentVelocity, smoothTime);

        // 始终盯着玩家
        transform.LookAt(target.position + Vector3.up * offset.y);
    }
}
