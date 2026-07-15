using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

/// <summary>
/// 攻击动作的各阶段
/// </summary>
public enum E_AttackStates { Idle, Windup, Impact, Cooldown}

public class MeeleFighter : MonoBehaviour
{
    [field: SerializeField] public float Health { get; private set; } = 25f;

    [SerializeField] private List<AttackData> attacks;
    [SerializeField] private List<AttackData> longRangeAttacks;
    [SerializeField] float longRangeAttackThreshold = 3f;
    [SerializeField] private GameObject sword;
    [SerializeField] private float rotateSpeed = 500f;

    public bool IsTakingHit { get; private set; } = false;

    public event Action<MeeleFighter> OnGotHit; // 受击僵直事件
    public event Action OnHitComplete;

    public List<AttackData> Attacks => attacks;
    public bool IsCounterable => AttackState == E_AttackStates.Windup && comboCount == 0;

    private BoxCollider swordCollider;
    private SphereCollider leftHandCollider, rightHandCollider, leftFootCollider, rightFootCollider;

    Animator animator;

    public bool InAction { get; private set; } = false;
    public bool InCounter { get; set; } = false;

    public E_AttackStates AttackState {  get; private set; }
    private bool doCombo;
    private int comboCount = 0;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (sword != null)
        {
            swordCollider = sword.GetComponent<BoxCollider>();
        }
        leftHandCollider = animator.GetBoneTransform(HumanBodyBones.LeftHand).GetComponent<SphereCollider>();
        rightHandCollider = animator.GetBoneTransform(HumanBodyBones.RightHand).GetComponent<SphereCollider>();
        leftFootCollider = animator.GetBoneTransform(HumanBodyBones.LeftFoot).GetComponent<SphereCollider>();
        rightFootCollider = animator.GetBoneTransform(HumanBodyBones.RightFoot).GetComponent<SphereCollider>();
        DisableAllHitboxes();
    }

    public void TryToAttack(MeeleFighter target = null)
    {
        if (!InAction)
        {
            StartCoroutine(Attack(target));
        }
        else if(AttackState == E_AttackStates.Impact || AttackState == E_AttackStates.Cooldown)
        {
            doCombo = true;
        }
    }

    /// <summary>
    /// 攻击协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator Attack(MeeleFighter target = null)
    {
        InAction = true;
        AttackState = E_AttackStates.Windup;

        var attack = attacks[comboCount];

        Vector3 attackDir = transform.forward;  // 默认攻击方向为当前朝向
        Vector3 startPos = transform.position;
        Vector3 targetPos = Vector3.zero;
        if (target != null)
        {
            var vecToTraget = target.transform.position - transform.position;
            vecToTraget.y = 0f;  // 忽略高度差

            float distance = vecToTraget.magnitude;
            attackDir = vecToTraget.normalized;
            
            // 如果目标距离较远且有远程攻击可用，则使用远程攻击
            if (distance > longRangeAttackThreshold && longRangeAttacks.Count > 0)
                attack = longRangeAttacks[0];

            if (attack.MoveToTarget)
            {
                if (distance <= attack.MaxMoveDistance)
                    targetPos = target.transform.position - attackDir * attack.DistanceFromTarget;  // 计算玩家应该移动到的目标位置
                else
                    targetPos = startPos + attackDir * attack.MaxMoveDistance;  // 如果目标太远，则只移动到最大移动距离处
            }
            
        }

        animator.CrossFade(attack.AnimName, 0.1f);  // 使用动画时间的0.1倍来淡入淡出

        yield return null;  // 等待一帧

        // 获取下一个动画的信息（因为执行时处于过渡阶段），参数为动画所在层级的索引
        var animState = animator.GetNextAnimatorStateInfo(1);

        float timer = 0f;
        while(timer <= animState.length)
        {
            if(IsTakingHit) break;  // 如果在攻击过程中被打断，则立即停止攻击

            timer += Time.deltaTime;
            float normalizedTime = timer / animState.length;    // 时间比值

            // 如果攻击需要移动且有目标，则在攻击动画的过程中平滑地移动玩家
            if (target != null && attack.MoveToTarget)
            {
                // 计算当前应该处于攻击动画的哪个阶段，并根据这个阶段来调整玩家的位置
                float percTime = (normalizedTime - attack.MoveStartTime) / (attack.MoveEndTime - attack.MoveStartTime);
                transform.position = Vector3.Lerp(startPos, targetPos, percTime);
            }

            // 转向攻击方向
            if (attackDir != Vector3.zero)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(attackDir), rotateSpeed * Time.deltaTime);
            }

            if(AttackState == E_AttackStates.Windup)
            {
                if (InCounter) break;

                if(normalizedTime >= attack.ImpactStartTime)
                {
                    AttackState = E_AttackStates.Impact;
                    EnableHitbox(attack);
                }
            }
            else if(AttackState == E_AttackStates.Impact)
            {
                if (normalizedTime >= attack.ImpactEndTime)
                {
                    AttackState = E_AttackStates.Cooldown;
                    DisableAllHitboxes();
                }
            }
            else if(AttackState == E_AttackStates.Cooldown)
            {
                if (doCombo)
                {
                    doCombo = false;
                    comboCount = (comboCount + 1) % attacks.Count;

                    StartCoroutine(Attack(target));
                    yield break;
                }
            }

            yield return null;
        }

        AttackState = E_AttackStates.Idle;
        comboCount = 0;
        InAction = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Hitbox") && !IsTakingHit && !InCounter)
        {
            var attacker = other.GetComponentInParent<MeeleFighter>();

            TakeDamage(5f);
            OnGotHit?.Invoke(attacker);

            if (Health > 0)
                StartCoroutine(PlayHitReaction(other.GetComponentInParent<MeeleFighter>()));
            else
            {
                PlayDeathAnimation(attacker);
            }
        }
    }

    public void TakeDamage(float damage)
    {
        Health = Mathf.Clamp(Health - damage, 0, Health);
    }

    /// <summary>
    /// 受击协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator PlayHitReaction(MeeleFighter attacker)
    {
        InAction = true;
        IsTakingHit = true;

        // 朝向攻击者
        var dispVec = attacker.transform.position - transform.position;
        dispVec.y = 0f;
        transform.rotation = Quaternion.LookRotation(dispVec);

        

        animator.CrossFade("SwordImpact", 0.2f);  // 使用动画时间的0.2倍来淡入淡出
        yield return null;  // 等待一帧

        // 获取下一个动画的信息（因为执行时处于过渡阶段），参数为动画所在层级的索引
        var animState = animator.GetNextAnimatorStateInfo(1);

        yield return new WaitForSeconds(animState.length * 0.8f);   // 不用等待受击动画完全结束，以便连续受击

        OnHitComplete?.Invoke();

        IsTakingHit = false;
        InAction = false;
    }

    private void PlayDeathAnimation(MeeleFighter attacker)
    {
        animator.CrossFade("FallBackDeath", 0.2f);
    }

    /// <summary>
    /// 反击逻辑
    /// </summary>
    /// <param name="opponent"></param>
    /// <returns></returns>
    public IEnumerator PerformCounterAttack(EnemyController opponent)
    {
        InAction = true;

        InCounter = true;
        opponent.Fighter.InCounter = true;
        opponent.ChangeState(E_EnemyStates.Dead);

        // 使攻击时玩家和敌人面对面
        var dispVec = opponent.transform.position - transform.position;
        dispVec.y = 0f;
        transform.rotation = Quaternion.LookRotation(dispVec);
        opponent.transform.rotation = Quaternion.LookRotation(-dispVec);

        var targetPos = opponent.transform.position - dispVec.normalized * 1.2f;  // 改变玩家位置至敌人面前n单位处

        animator.CrossFade("CounterAttack", 0.2f);  // 使用动画时间的0.2倍来淡入淡出
        opponent.Animator.CrossFade("CounterAttackVictim", 0.2f);
        yield return null;  // 等待一帧

        // 获取下一个动画的信息（因为执行时处于过渡阶段），参数为动画所在层级的索引
        var animState = animator.GetNextAnimatorStateInfo(1);

        float timer = 0f;
        while (timer < animState.length)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, 5 * Time.deltaTime);

            yield return null;
            timer += Time.deltaTime;
        }

        //yield return new WaitForSeconds(animState.length * 0.8f);   // 不用等待受击动画完全结束，以便连续受击

        InCounter = false;
        opponent.Fighter.InCounter = false;

        InAction = false;
    }

    void EnableHitbox(AttackData attack)
    {
        switch (attack.HitboxToUse)
        {
            case E_AttackHitbox.Sword:
                swordCollider.enabled = true;
                break;
            case E_AttackHitbox.LeftHand:
                leftHandCollider.enabled = true;
                break;
            case E_AttackHitbox.RightHand:
                rightHandCollider.enabled = true;
                break;
            case E_AttackHitbox.LeftFoot:
                leftFootCollider.enabled = true;
                break;
            case E_AttackHitbox.RightFoot:
                rightFootCollider.enabled = true;
                break;
        }
    }

    private void DisableAllHitboxes()
    {
        if (swordCollider != null)
            swordCollider.enabled = false;
        if (leftHandCollider != null)
            leftHandCollider.enabled = false;
        if (rightHandCollider != null)
            rightHandCollider.enabled = false;
        if (leftFootCollider != null)
            leftFootCollider.enabled = false;
        if (rightFootCollider != null)
            rightFootCollider.enabled = false;
    }
}
