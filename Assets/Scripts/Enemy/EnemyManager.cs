using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private CombatController player;
    [SerializeField] private Vector2 timeRangeBetweenAttacks = new Vector2(1, 4);

    [field: SerializeField] public LayerMask EnemyLayer { get; private set; }

    public static EnemyManager Instance { get; private set; }

    private List<EnemyController> enemiesInRange = new List<EnemyController>();
    private float attackCooldownTimer = 1f;
    private float timer = 0f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (enemiesInRange.Count == 0) return;

        // 如果没有一个敌人处于攻击状态
        if(!enemiesInRange.Any(e => e.IsInState(E_EnemyStates.Attack)))
        {
            if(attackCooldownTimer > 0) attackCooldownTimer -= Time.deltaTime;
            else
            {
                var attackingEnemy = SelectEnemyForAttack();
                if (attackingEnemy != null)
                {
                    attackingEnemy.ChangeState(E_EnemyStates.Attack);
                    attackCooldownTimer = Random.Range(timeRangeBetweenAttacks.x, timeRangeBetweenAttacks.y);
                }
            }
        }

        // 降低调用频率，优化性能
        if (timer >= 0.1f)
        {
            var closestEnemy = GetClosesEnemyToDir(player.GetTargetingDir());
            if (closestEnemy != null && closestEnemy != player.TargetEnemy)
            {
                var prevEnemy = player.TargetEnemy;
                player.TargetEnemy = closestEnemy;
                // 更改高亮敌人
                player?.TargetEnemy?.MeshHighlighter.HighlightMesh(true);
                prevEnemy?.MeshHighlighter.HighlightMesh(false);
            }
            timer = 0f;
        }

        timer += Time.deltaTime;
    }

    public void AddEnemyInRange(EnemyController enemy)
    {
        if (!enemiesInRange.Contains(enemy))
        {
            enemiesInRange.Add(enemy);
        }
    }

    public void RemoveEnemyInRange(EnemyController enemy)
    {
        enemiesInRange.Remove(enemy);

        if (enemy == player.TargetEnemy)
        {
            enemy.MeshHighlighter.HighlightMesh(false); // 移除敌人身上的高亮
            player.TargetEnemy = GetClosesEnemyToDir(player.GetTargetingDir());
            player.TargetEnemy?.MeshHighlighter.HighlightMesh(true);
        }
    }

    private EnemyController SelectEnemyForAttack()
    {
        // 返回战斗状态时间最长的
        return enemiesInRange.OrderByDescending(e => e.CombatMovementTimer).FirstOrDefault(e => e.Target != null && e.IsInState(E_EnemyStates.CombatMovement));
    }

    public EnemyController GetAttackingEnemy()
    {
        return enemiesInRange.FirstOrDefault(e => e.IsInState(E_EnemyStates.Attack));
    }

    /// <summary>
    /// 离玩家视线方向最近的敌人
    /// </summary>
    /// <returns></returns>
    public EnemyController GetClosesEnemyToDir(Vector3 direction)
    {
        float minDistance = Mathf.Infinity; // 无穷大
        EnemyController closestEnemy = null;

        foreach(var enemy in enemiesInRange)
        {
            var vecToEnemy = enemy.transform.position -player.transform.position;
            vecToEnemy.y = 0;
            // 敌人到玩家朝向射线的距离：targetingDir * sin(theta)
            float angle = Vector3.Angle(direction, vecToEnemy);
            float distance = vecToEnemy.magnitude * Mathf.Sin(angle * Mathf.Deg2Rad);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }
}
