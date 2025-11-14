// ChongFeng_Buff.cs
using UnityEngine;

public class ChongFeng_Buff : BaseBuff
{
    private int attackBonus;

    public ChongFeng_Buff(PlayerCharacter target, int duration, int attackBonus) : base(target, duration)
    {
        this.BuffName = "ChongFeng_Buff";
        this.attackBonus = attackBonus;
    }

    public override void OnApply()
    {
        // "物理攻击增加1点"
        Debug.Log($"[ChongFeng_Buff] {target.name} 获得【冲锋】! 攻击 +{attackBonus}");
        target.physicalAttack += attackBonus;
    }

    public override void OnRemove()
    {
        // 移除时还原属性
        Debug.Log($"[ChongFeng_Buff] {target.name} 失去【冲锋】! 攻击 -{attackBonus}");
        target.physicalAttack -= attackBonus;
    }

    // --- 3. 移除逻辑 ---

    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        // "当科耐特受到非真实伤害时，结束【冲锋】状态。"
        if (type != DamageType.True && finalDamage > 0)
        {
            Debug.Log("[ChongFeng_Buff] 受到非真实伤害，【冲锋】结束。");

            // (*** 核心修复 ***)
            // 我们在 IsFinished() 中检查 Duration == 0，
            // 所以这里我们必须明确地将 Duration 设为 0 来终止Buff。
            this.Duration = 0;
        }
    }

    /// <summary>
    /// 覆盖 IsFinished 逻辑。
    /// 【冲锋】Buff 只有在 Duration 被【OnAfterTakeDamage】显式设为 0 时才算 "结束"。
    /// Duration = -1 (无限期) 不应被视为 "结束"。
    /// </summary>
    public override bool IsFinished()
    {
        // 只有当 Duration 明确为 0 时，才算结束
        return Duration == 0;
    }

    /// <summary>
    /// 覆盖 OnRoundEnd 逻辑。
    /// 我们的 Duration 是 -1 (或 0)，不需要基础的 (Duration > 0) 递减逻辑。
    /// 我们什么都不做，只等待 OnAfterTakeDamage 将 Duration 设为 0。
    /// </summary>
    public override void OnRoundEnd()
    {

    }
}