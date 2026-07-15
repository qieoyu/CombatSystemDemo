using System.Collections;
using UnityEngine;

public class GettingHitState : State<EnemyController>
{
    [SerializeField] float stunnTime = 0.5f;

    private EnemyController enemy;

    public override void Enter(EnemyController owner)
    {
        StopAllCoroutines();

        enemy = owner;
        enemy.Fighter.OnHitComplete += () => StartCoroutine(GoToCombatMovement());
    }

    private IEnumerator GoToCombatMovement()
    {
        yield return new WaitForSeconds(stunnTime);

        if(!enemy.IsInState(E_EnemyStates.Dead))
            enemy.ChangeState(E_EnemyStates.CombatMovement);
    }
}
