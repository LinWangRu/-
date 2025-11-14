using UnityEngine;

/// <summary>
/// 【寒冷】Debuff (印记) 
/// 继承自 BaseDebuff
/// 这是一个“印记”类Buff，它会叠加实例，并且永不自动过期。
/// </summary>
public class HanLeng_Debuff : BaseDebuff
{
    public const string BUFF_NAME = "寒冷";

    public HanLeng_Debuff(PlayerCharacter target) : base(target, -1) // 持续时间设为-1（永久）
    {
        this.BuffName = BUFF_NAME;
    }

    public override void OnApply()
    {
        // (可选：更新UI，显示1层印记)
        Debug.Log($"[HanLeng_Debuff] {target.name} 获得1层【寒冷】。");
    }

    public override void OnRemove()
    {
        // (可选：更新UI)
        Debug.Log($"[HanLeng_Debuff] {target.name} 的1层【寒冷】被移除了。");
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
        return false; // 【寒冷】印记永不“完成”，只能被消耗
    }
}