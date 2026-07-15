using UnityEngine;

public class DeadState : State<EnemyController>
{
    public override void Enter(EnemyController owner)
    {
        owner.VisionSensor.gameObject.SetActive(false); // 失活敌人的视觉传感器，死亡后不再生效
        EnemyManager.Instance.RemoveEnemyInRange(owner);

        owner.NavAgent.enabled = false;
        owner.CharacterController.enabled = false;
    }
}
