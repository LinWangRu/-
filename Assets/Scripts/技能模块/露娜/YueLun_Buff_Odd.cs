using UnityEngine;

/// <summary>
/// 【月轮】奇数回合增益 (永久，可移除)
/// </summary>
public class YueLun_Buff_Odd : BaseBuff
{
    public const string BUFF_NAME = "月轮-奇";

    public YueLun_Buff_Odd(PlayerCharacter target) : base(target, -1) // 永久
    {
        this.BuffName = BUFF_NAME;
    }

    // "奇数，获得1点物理攻击和1点法术防御" 
    public override void OnApply()
    {
        Debug.Log($"[YueLun_Buff_Odd] {target.name} 获得 +1 物攻, +1 法防。");
        target.physicalAttack += 1;
        target.magicalDefense += 1;
    }

    public override void OnRemove()
    {
        Debug.Log($"[YueLun_Buff_Odd] {target.name} 失去 +1 物攻, +1 法防。");
        target.physicalAttack -= 1;
        target.magicalDefense -= 1;
    }

    public override void OnRoundEnd() { /* 永不减少 */ }
    public override bool IsFinished() { return false; /* 永不结束 */ }
}
