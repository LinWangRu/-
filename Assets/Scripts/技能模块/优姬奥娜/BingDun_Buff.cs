using UnityEngine;

/// <summary>
/// 【冰盾】Buff本身。
/// 继承自 BaseBuff。
/// (已修正: 覆盖 IsFinished() 以防止被自动移除)
/// </summary>
public class BingDun_Buff : BaseBuff
{
    public BingDun_Buff(PlayerCharacter target, int duration) : base(target, duration)
    {
        this.BuffName = XueYin_Skill.BINGDUN_BUFF_NAME;
        this.Duration = duration; // (-1 = 无限，直到被消耗)
    }

    public override void OnApply()
    {
        Debug.Log($"[BingDun_Buff] {target.name} 获得了【冰盾】！");

    }

    public override void OnRemove()
    {
        Debug.Log($"[BingDun_Buff] {target.name} 失去了【冰盾】！");

    }

    /// <summary>
    /// 覆盖 OnRoundEnd，*不*调用 base.OnRoundEnd()。
    /// 这可以防止 Duration 减少。
    /// </summary>
    public override void OnRoundEnd()
    {
        // 保持为空，使印记永久存在
    }

    /// <summary>
    /// 覆盖 IsFinished，返回 false。
    /// 这可以防止 BuffManager 在 Duration <= 0 时清除它。
    /// </summary>
    public override bool IsFinished()
    {
        return false; // 【冰盾】永不“完成”，只能被消耗
    }
}