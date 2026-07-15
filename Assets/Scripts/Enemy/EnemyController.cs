using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum E_EnemyStates { Idle, CombatMovement, Attack, RetreatAfterAttack, Dead, GettingHit }

public class EnemyController : MonoBehaviour
{
    [field: SerializeField] public float Fov { get; private set; } = 180f;
    [field: SerializeField] public float AlertRange { get; private set; } = 10f;
    public List<MeeleFighter> TargetsInRange { get; set; } = new List<MeeleFighter>();
    public StateMachine<EnemyController> StateMachine {  get; private set; }
    public MeeleFighter Target { get; set; }
    public float CombatMovementTimer { get; set; } = 0f;    // 进入战斗状态的时长

    private Dictionary<E_EnemyStates, State<EnemyController>> stateDict;

    public NavMeshAgent NavAgent { get; private set; }
    public CharacterController CharacterController { get; private set; }
    public Animator Animator { get; private set; }
    public MeeleFighter Fighter { get; private set; }
    public SkinnedMeshHighlighter MeshHighlighter { get; private set; }
    public VisionSensor VisionSensor { get; set; }

    private Vector3 prevPos;

    private void Start()
    {
        NavAgent = GetComponent<NavMeshAgent>();
        CharacterController = GetComponent<CharacterController>();
        Animator = GetComponent<Animator>();
        Fighter = GetComponent<MeeleFighter>();
        MeshHighlighter = GetComponent<SkinnedMeshHighlighter>();

        stateDict = new Dictionary<E_EnemyStates, State<EnemyController>>();
        stateDict[E_EnemyStates.Idle] = GetComponent<IdleState>();
        stateDict[E_EnemyStates.CombatMovement] = GetComponent<CombatMovementState>();
        stateDict[E_EnemyStates.Attack] = GetComponent<AttackState>();
        stateDict[E_EnemyStates.RetreatAfterAttack] = GetComponent<RetreatAfterAttackState>();
        stateDict[E_EnemyStates.Dead] = GetComponent<DeadState>();
        stateDict[E_EnemyStates.GettingHit] = GetComponent<GettingHitState>();

        StateMachine = new StateMachine<EnemyController>(this);
        StateMachine.ChangeState(stateDict[E_EnemyStates.Idle]);

        prevPos = transform.position;

        Fighter.OnGotHit += (MeeleFighter attacker) =>
        {
            if (Fighter.Health > 0)
            {
                if(Target == null)
                {
                    Target = attacker;
                    AlertNearbyEnemies();
                }
                ChangeState(E_EnemyStates.GettingHit);
            }
            else
                ChangeState(E_EnemyStates.Dead);
        };
    }

    private void Update()
    {
        StateMachine.Execute();

        // v = dx / dt;
        var deltaPos = Animator.applyRootMotion ? Vector3.zero : transform.position - prevPos;
        var velocity = deltaPos / Time.deltaTime;

        float forwardSpeed = Vector3.Dot(velocity, transform.forward);  // 正前方速度分量大小
        Animator.SetFloat("forwardSpeed", forwardSpeed / NavAgent.speed, 0.2f, Time.deltaTime);   // 0.2阻尼

        float angle = Vector3.SignedAngle(transform.forward, velocity, Vector3.up);
        float strafeSpeed = Mathf.Sin(angle * Mathf.Deg2Rad);
        //float strafeSpeed = Vector3.Dot(velocity, transform.right) / NavAgent.speed;
        Animator.SetFloat("strafeSpeed", strafeSpeed, 0.2f, Time.deltaTime);

        // 如果玩家死了，移除目标
        if (Target?.Health <= 0)
        {
            TargetsInRange.Remove(Target);
            EnemyManager.Instance.RemoveEnemyInRange(this);
        }

        prevPos = transform.position;
    }

    public void ChangeState(E_EnemyStates state)
    {
        StateMachine.ChangeState(stateDict[state]);
    }

    public bool IsInState(E_EnemyStates state)
    {
        return StateMachine.CurrentState == stateDict[state];
    }

    public MeeleFighter FindTarget()
    {
        foreach (var target in TargetsInRange)
        {
            var vecToTarget = target.transform.position - transform.position;   // 本体到目标位置的向量
            float angle = Vector3.Angle(transform.forward, vecToTarget);    // 朝向和目标向量的夹角
            // 如果目标在视野内
            if (angle <= Fov / 2)
            {
                return target;
            }
        }

        return null;
    }

    public void AlertNearbyEnemies()
    {
        // 获取一定范围内的敌人并将它们添加到TargetsInRange中
        // Physics.OverlapBox: 在一个盒形范围内检测碰撞体，返回一个包含所有碰撞体的数组。
        // 参数包括盒子中心位置、半尺寸、旋转和层掩码。
        var colliders = Physics.OverlapBox(transform.position, new Vector3(AlertRange, 1f, AlertRange)
            , Quaternion.identity, EnemyManager.Instance.EnemyLayer);

        foreach (var collider in colliders)
        {
            if(collider.gameObject == gameObject)    // 排除自己
                continue;
            var nearbyEnemy = collider.GetComponent<EnemyController>();
            if(nearbyEnemy != null && nearbyEnemy.Target == null)
            {
                nearbyEnemy.Target = Target;
                nearbyEnemy.ChangeState(E_EnemyStates.CombatMovement);
            }
        }
    }
}
