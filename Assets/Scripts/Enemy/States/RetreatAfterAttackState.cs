using UnityEngine;

public class RetreatAfterAttackState : State<EnemyController>
{
    [SerializeField] private float backwardWalkSpeed = 1.5f;
    [SerializeField] private float distanceToRetreat = 3f;

    private EnemyController enemy;
    private Vector3 targetPos;

    public override void Enter(EnemyController owner)
    {
        enemy = owner;
        targetPos = enemy.Target.transform.position;
    }

    public override void Execute()
    {
        if(Vector3.Distance(enemy.transform.position, targetPos) >= distanceToRetreat)
        {
            enemy.ChangeState(E_EnemyStates.CombatMovement);
            return;
        }

        // 敌人后退
        var vecToTarget = enemy.Target.transform.position - enemy.transform.position;
        enemy.NavAgent.Move(-vecToTarget.normalized * backwardWalkSpeed * Time.deltaTime);

        // 确保敌人朝向玩家
        vecToTarget.y = 0;  // 防止敌人上下旋转
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(vecToTarget), 500f * Time.deltaTime);
    }

    public override void Exit()
    {

    }
}
