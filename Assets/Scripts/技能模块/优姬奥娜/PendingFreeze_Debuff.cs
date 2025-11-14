using UnityEngine;

/// <summary>
/// “待冰冻”Debuff (隐藏标记)
/// 继承自 BaseDebuff
/// 在 OnRoundStart 时会被 ShengQi_Skill 转换为【冰冻】Debuff。
/// </summary>
public class PendingFreeze_Debuff : BaseDebuff
{
    public const string BUFF_NAME = "PendingFreeze";

    public PendingFreeze_Debuff(PlayerCharacter target) : base(target, 1) // 持续1轮
    {
        this.BuffName = BUFF_NAME;
    }

    // (这个Buff是隐藏的，所以 OnApply 和 OnRemove 保持最小化)
    public override void OnApply()
    {
        Debug.Log($"[PendingFreeze] {target.name} 已被标记，将在下回合冰冻。");
    }

    public override void OnRemove()
    {
        Debug.Log($"[PendingFreeze] {target.name} 的标记被消耗。");
    }
}
