using UnityEngine;

[CreateAssetMenu(menuName = "Combat System/Create a new attack")]
public class AttackData : ScriptableObject
{
    [field: SerializeField] public string AnimName { get; private set; }

    [field: SerializeField] public E_AttackHitbox HitboxToUse { get; private set; }

    // 出伤阶段时间占比
    [field: SerializeField] public float ImpactStartTime {  get; private set; }
    [field: SerializeField] public float ImpactEndTime { get; private set; }

    [field: Header("移向目标")]
    [field: SerializeField] public bool MoveToTarget { get; private set; }  // 是否在攻击过程中移动到目标位置，适用于敌人攻击
    [field: SerializeField] public float DistanceFromTarget { get; private set; } = 0.5f;   // 移动到目标位置时与目标的距离
    [field: SerializeField] public float MaxMoveDistance { get; private set; } = 2f;   // 最大移动距离
    [field: SerializeField] public float MoveStartTime { get; private set; } = 0f;  // 移动开始时间占比
    [field: SerializeField] public float MoveEndTime { get; private set; } = 1f;    // 移动结束时间占比
}

public enum E_AttackHitbox { Sword, LeftHand, RightHand, LeftFoot, RightFoot}
