using UnityEngine;

/// <summary>
/// 【月华-待定】Debuff (临时)
/// 继承自 BaseDebuff
/// 持续1轮，当它被移除时 (即下一轮开始)，它会施加【月华】(持续1轮)。
/// </summary>
public class YueHua_Pending_Debuff : BaseDebuff
{
    public YueHua_Pending_Debuff(PlayerCharacter target) : base(target, 1) // 持续1轮
    {
        this.BuffName = "月华(待定)";
    }

    public override void OnApply()
    {
        Debug.Log($"[YueHua] {target.name} 将在下回合获得【月华】。");
    }

    /// <summary>
    /// 核心：当这个1轮的Buff被移除时，施加持续1轮的【月华】
    /// </summary>
    public override void OnRemove()
    {
        Debug.Log($"[YueHua] {target.name} 的【月华(待定)】移除，获得【月华】(1轮)！");

        // 确保目标还活着
        if (target != null && target.currentHealth > 0)
        {
            // 施加持续1轮的【月华】
            target.BuffManager.AddBuff(new YueHua_Active_Debuff(target, 1));
        }
    }
}