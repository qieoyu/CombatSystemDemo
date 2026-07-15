using System.Diagnostics.Contracts;
using UnityEngine;

public class CombatController : MonoBehaviour
{
    private EnemyController targetEnemy;
    public EnemyController TargetEnemy
    {
        get => targetEnemy;
        set
        {
            targetEnemy = value;
            if (targetEnemy == null)
            {
                CombatMode = false;
            }
        }
    }

    // public bool CombatMode {  get; set; }
    private bool combatMode;
    public bool CombatMode
    {
        get => combatMode;
        set
        {
            combatMode = value;
            if(TargetEnemy == null) combatMode = false;
            animator.SetBool("combatMode", combatMode);
        }
    }

    private MeeleFighter meeleFighter;
    private Animator animator;
    private CameraController cam;

    private void Awake()
    {
        meeleFighter = GetComponent<MeeleFighter>();
        animator = GetComponent<Animator>();
        cam = Camera.main.GetComponent<CameraController>();
    }

    private void Start()
    {
        // 监听玩家被攻击事件，切换目标敌人
        meeleFighter.OnGotHit += (MeeleFighter attacker) =>
        {
            if(CombatMode && attacker != TargetEnemy?.Fighter)
            {
                TargetEnemy = attacker.GetComponent<EnemyController>();
            }
        };
    }

    private void Update()
    {
        if(meeleFighter.Health <= 0)
        {
            combatMode = false;
            return;
        }
        if (Input.GetButtonDown("Attack") && !meeleFighter.IsTakingHit)
        {
            var attackingEnemy = EnemyManager.Instance.GetAttackingEnemy();

            // 检测正在攻击可以反击的敌人
            if(attackingEnemy != null && attackingEnemy.Fighter.IsCounterable && !meeleFighter.InAction)
            {
                StartCoroutine(meeleFighter.PerformCounterAttack(attackingEnemy));
            }
            else 
            {
                // 否则攻击玩家面向方向最近的敌人, 如果玩家没有输入方向(受击被迫转向)，则攻击面向方向最近的敌人
                var enemyToAttack = EnemyManager.Instance.GetClosesEnemyToDir(PlayerController.Instance.GetIntentDirection());
                
                meeleFighter.TryToAttack(enemyToAttack?.Fighter);
                CombatMode = true;
            }
        }

        if (Input.GetButtonDown("LockOn"))
        {
            CombatMode = !CombatMode;
        }
    }

    private void OnAnimatorMove()
    {
        if(!meeleFighter.InCounter)
            transform.position += animator.deltaPosition;
        transform.rotation *= animator.deltaRotation;
    }

    /// <summary>
    /// 玩家视线方向，即从相机到玩家的向量
    /// </summary>
    /// <returns></returns>
    public Vector3 GetTargetingDir()
    {
        if (!CombatMode)
        {
            var vecFromCam = transform.position - cam.transform.position;
            vecFromCam.y = 0;
            return vecFromCam.normalized;
        }
        else
        {
            return transform.forward;
        }
    }
}
