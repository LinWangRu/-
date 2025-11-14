using UnityEngine;

/// <summary>
/// 基础 Debuff 类 (继承自 BaseBuff)
/// 所有负面效果 (如中毒, 冰冻, 嘲讽) 都应从此类继承。
/// </summary>
public abstract class BaseDebuff : BaseBuff
{
    // 构造函数，只是简单地调用基类(BaseBuff)的构造函数
    public BaseDebuff(PlayerCharacter target, int duration) : base(target, duration)
    {
        // 你可以在这里设置所有Debuff的共性, 比如 IsCleansable = true
    }
}