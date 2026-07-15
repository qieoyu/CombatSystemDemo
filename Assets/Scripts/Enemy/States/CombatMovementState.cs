using UnityEngine;

public enum E_AICombatStates { Idle, Chase, Circling }

public class CombatMovementState : State<EnemyController>
{
    [SerializeField] private float distanceToStand = 3f;
    [SerializeField] private float adjustDistanseThreshold = 1f;    // 调整距离阈值
    [SerializeField] private Vector2 idleTimeRange = new Vector2(2, 5);
    [SerializeField] private Vector2 circlingTimeRange = new Vector2(1, 3);
    [SerializeField] private float circlingSpeed = 20f;

    private float timer = 0;
    private int circlingDir = 1;

    EnemyController enemy;

    E_AICombatStates state;

    public override void Enter(EnemyController owner)
    {
        enemy = owner;

        enemy.NavAgent.stoppingDistance = distanceToStand;

        enemy.CombatMovementTimer = 0f;

        enemy.Animator.SetBool("combatMode", true);
    }

    public override void Execute()
    {
        

        if(enemy.Target.Health <= 0)
        {
            enemy.Target = null;
            enemy.ChangeState(E_EnemyStates.Idle);
            return;
        }

        if(Vector3.Distance(enemy.Target.transform.position, enemy.transform.position) > distanceToStand + adjustDistanseThreshold)
        {
            StartChase();
        }

        switch (state)
        {
            case E_AICombatStates.Idle:
                if(timer <= 0f)
                {
                    if(Random.Range(0, 2) == 0) // 1/2概率
                    {
                        StartIdle();
                    }
                    else
                    {
                        StartCircling();
                    }
                }
                break;
            case E_AICombatStates.Chase:
                if(Vector3.Distance(enemy.Target.transform.position, enemy.transform.position) <= distanceToStand + 0.03f)
                {
                    StartIdle();
                    return;
                }
                
                enemy.NavAgent.SetDestination(enemy.Target.transform.position); // 设置跟随目标
                break;
            case E_AICombatStates.Circling:
                if(timer <= 0f)
                {
                    StartIdle();
                    return;
                }
                //transform.RotateAround(enemy.Target.transform.position, Vector3.up , circlingDir * circlingSpeed * Time.deltaTime);

                var vecToTarget = enemy.transform.position - enemy.Target.transform.position; // 玩家位置指向敌人位置的向量
                var rotatePos = Quaternion.Euler(0, circlingDir * circlingSpeed * Time.deltaTime, 0) * vecToTarget; // 移动目标
                enemy.NavAgent.Move(rotatePos - vecToTarget);
                enemy.transform.rotation = Quaternion.LookRotation(-rotatePos);

                break;
        }

        if(timer > 0f) timer -= Time.deltaTime;

        enemy.CombatMovementTimer += Time.deltaTime;
    }

    public override void Exit()
    {
        enemy.CombatMovementTimer = 0f;
    }

    private void StartChase()
    {
        state = E_AICombatStates.Chase;
    }

    private void StartIdle()
    {
        state = E_AICombatStates.Idle;
        timer = Random.Range(idleTimeRange.x, idleTimeRange.y + 1);

        
    }

    private void StartCircling()
    {
        state = E_AICombatStates.Circling;

        enemy.NavAgent.ResetPath();
        timer = Random.Range(circlingTimeRange.x, circlingTimeRange.y + 1);

        circlingDir = Random.Range(0, 2) == 0 ? -1 : 1;
    }

}
