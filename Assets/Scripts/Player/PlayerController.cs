using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance {  get; private set; }

    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float rotationSpeed = 500.0f;

    [Header("地面检测设置")]
    [SerializeField] float groundCheckRadius = 0.2f;    //检测半径
    [SerializeField] Vector3 groundCheckOffset; //检测中心位置偏移
    [SerializeField] LayerMask groundLayer;

    private Quaternion targetRotation;

    private CameraController cameraController;
    private Animator animator;
    private CharacterController characterController;
    private MeeleFighter meeleFighter;
    private CombatController combatController;

    private bool isGrounded;

    private float ySpeed;

    public Vector3 InputDir { get; private set; }

    private void Awake()
    {
        Instance = this;
        cameraController = Camera.main.GetComponent<CameraController>();
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
        meeleFighter = GetComponent<MeeleFighter>();
        combatController = GetComponent<CombatController>();
    }

    private void Update()
    {
        if (meeleFighter.InAction || meeleFighter.Health <= 0)
        {
            targetRotation = transform.rotation;
            animator.SetFloat("forwardSpeed", 0f);    // 防止动作结束自动播放移动动画
            return;
        }

        GroundCheck();

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        float moveAmount = Mathf.Clamp01(Mathf.Abs(h) + Mathf.Abs(v)); // Mathf.Abs(): 绝对值, Mathf.Clamp01(): 将值限制在0-1

        var moveInput = (new Vector3(h, 0, v)).normalized;

        var moveDir = cameraController.planarRotation * moveInput;
        InputDir = moveDir;

        if (isGrounded)
        {
            ySpeed = -0.5f;
        }
        else
        {
            ySpeed += Physics.gravity.y * Time.deltaTime;   //计算物理加速度
        }

        var velocity = moveDir * moveSpeed; // 先设置水平速度
        
        // 如果玩家进入战斗模式
        if (combatController.CombatMode)
        {
            velocity /= 4f;

            // 旋转并朝向敌人
            var targetVec = combatController.TargetEnemy.transform.position - transform.position;
            targetVec.y = 0f;

            if (moveAmount > 0) // 防止不移动时方向改变
            {
                targetRotation = Quaternion.LookRotation(targetVec);  // 期望旋转：移动方向旋转值
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation
                , rotationSpeed * Time.deltaTime);  // 平滑后的实际旋转
            }

            // 将速度分为前向和侧向
            float forwardSpeed = Vector3.Dot(velocity, transform.forward);  // 正前方速度分量大小
            animator.SetFloat("forwardSpeed", forwardSpeed / moveSpeed, 0.2f, Time.deltaTime);   // 0.2阻尼

            float angle = Vector3.SignedAngle(transform.forward, velocity, Vector3.up);
            float strafeSpeed = Mathf.Sin(angle * Mathf.Deg2Rad);
            //float strafeSpeed = Vector3.Dot(velocity, transform.right) / NavAgent.speed;
            animator.SetFloat("strafeSpeed", strafeSpeed, 0.2f, Time.deltaTime);
        }
        // 否则正常移动
        else
        {
            if (moveAmount > 0) // 防止不移动时方向改变
            {
                targetRotation = Quaternion.LookRotation(moveDir);  // 期望旋转：移动方向旋转值
            }
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation
                , rotationSpeed * Time.deltaTime);  // 平滑后的实际旋转

            animator.SetFloat("forwardSpeed", moveAmount, 0.2f, Time.deltaTime);  // 持续0.2s，使动画不会立即停止
        }

        velocity.y = ySpeed;    // 再加上下落速度
        characterController.Move(velocity * Time.deltaTime);
    }

    private void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 1, 0, 0.5f);
        Gizmos.DrawSphere(transform.TransformPoint(groundCheckOffset), groundCheckRadius);
    }

    public Vector3 GetIntentDirection()
    {
        return InputDir != Vector3.zero ? PlayerController.Instance.InputDir : transform.forward;
    }
}
