using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform followTarget;
    [SerializeField] private float distance = 5f;
    [SerializeField] private Vector3 framingOffset;

    [SerializeField] private float rotationSpeed = 2f;

    [Header("竖直方向旋转角限制")]
    [SerializeField] private float minVerticalAngle = -45f;
    [SerializeField] private float maxVerticalAngle = 45f;

    [Header("反转旋转轴")]
    [SerializeField] private bool invertX;
    [SerializeField] private bool invertY;

    private float rotationY;    // 水平选择（绕Y轴）
    private float rotationX;

    private float invertXVal;   // 反转轴正负
    private float invertYVal;

    public Quaternion planarRotation => Quaternion.Euler(0, rotationY, 0);  // 水平旋转，给PlayerController调用

    void Start()
    {
        // 隐藏并锁定光标
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        invertXVal = (invertX) ? -1 : 1;
        invertYVal = (invertY) ? -1 : 1;
        rotationY += Input.GetAxis("Camera X") * rotationSpeed * invertXVal;  // 鼠标水平移动
        rotationX += Input.GetAxis("Camera Y") * rotationSpeed * invertYVal;
        rotationX = Mathf.Clamp(rotationX, minVerticalAngle, maxVerticalAngle); // 将rotationX限制在两个值之间
        var targetRotation = Quaternion.Euler(rotationX, rotationY, 0); // Quaternion.Euler()：将欧拉角转换为四元数
        var focusPosition = followTarget.position + framingOffset;

        transform.position = focusPosition - targetRotation * new Vector3(0, 0, distance);  // 旋转×距离，Quaternion必须在前
        transform.rotation = targetRotation;
    }
}
