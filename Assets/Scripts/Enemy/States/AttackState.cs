using System.Collections;
using UnityEngine;

public class AttackState : State<EnemyController>
{
    [SerializeField] private float attackDistance = 1f;

    private EnemyController enemy;
    private bool isAttacking;

    public override void Enter(EnemyController owner)
    {
        enemy = owner;

        enemy.NavAgent.stoppingDistance = attackDistance;
    }

    public override void Execute()
    {
        if (isAttacking) return;

        enemy.NavAgent.SetDestination(enemy.Target.transform.position);

        if(Vector3.Distance(enemy.transform.position, enemy.Target.transform.position) <= attackDistance + 0.03f)
        {
            StartCoroutine(Attack(Random.Range(1, enemy.Fighter.Attacks.Count + 1)));   // Ëæ»úÁ¬»÷Êý
        }
    }

    public override void Exit()
    {
        enemy.NavAgent.ResetPath();
    }

    private IEnumerator Attack(int comboCount)
    {
        isAttacking = true;
        enemy.Animator.applyRootMotion = true;

        enemy.Fighter.TryToAttack(enemy.Target);

        for (int i = 1; i < comboCount; i++)
        {
            yield return new WaitUntil(() => enemy.Fighter.AttackState == E_AttackStates.Cooldown);
            enemy.Fighter.TryToAttack(enemy.Target);
        }

        yield return new WaitUntil(() => enemy.Fighter.AttackState == E_AttackStates.Idle);

        enemy.Animator.applyRootMotion = false;
        isAttacking = false;
        if(enemy.IsInState(E_EnemyStates.Attack))   // Ö»ÔÚ¹¥»÷×´Ì¬ÇÐ»»£¬·ÀÖ¹ËÀÍöºóÇÐ»»×´Ì¬
            enemy.ChangeState(E_EnemyStates.RetreatAfterAttack);
    }
}
