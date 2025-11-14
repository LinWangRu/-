using UnityEngine;

/// <summary>
/// 【月轮】偶数回合增益 (永久，可移除)
/// </summary>
public class YueLun_Buff_Even : BaseBuff
{
    public const string BUFF_NAME = "月轮-偶";

    public YueLun_Buff_Even(PlayerCharacter target) : base(target, -1) // 永久
    {
        this.BuffName = BUFF_NAME;
    }

    // "偶数，获得1点法术攻击和1点物理防御" 
    public override void OnApply()
    {
        Debug.Log($"[YueLun_Buff_Even] {target.name} 获得 +1 法攻, +1 物防。");
        target.magicalAttack += 1;
        target.physicalDefense += 1;
    }

    public override void OnRemove()
    {
        Debug.Log($"[YueLun_Buff_Even] {target.name} 失去 +1 法攻, +1 物防。");
        target.magicalAttack -= 1;
        target.physicalDefense -= 1;
    }

    public override void OnRoundEnd() { /* 永不减少 */ }
    public override bool IsFinished() { return false; /* 永不结束 */ }
}