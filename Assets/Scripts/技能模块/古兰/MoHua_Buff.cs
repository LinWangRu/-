using UnityEngine;

public class MoHua_Buff : BaseBuff
{
    private int attackIncrease;
    private int rangeIncrease;
    private int originalMaxHealth;

    public MoHua_Buff(PlayerCharacter target, int duration, int attInc, int rangeInc, int healthProxy, int originalMaxHP)
        : base(target, duration)
    {
        this.BuffName = "MoHuaBuff";
        this.attackIncrease = attInc;
        this.rangeIncrease = rangeInc;
        // 保存原始的最大体力，以便Buff结束后恢复
        this.originalMaxHealth = originalMaxHP;

        // "体力当前视为无限"
        // 我们通过修改 MaxHealth 为0/-1 来触发UI显示"∞"
        // (参考 PlayerCharacter.cs 的 UpdateHealthUI 方法)
        target.baseData.maxHealth = 0;
        target.currentHealth = healthProxy;
    }

    public override void OnApply()
    {
        // 自身物理攻击增加1点
        target.physicalAttack += attackIncrease;

        // 攻击距离增加1点
        // (需要 PlayerCharacter.cs 中有 currentAttackRange)
        target.currentAttackRange += rangeIncrease;

        Debug.Log($"【魔化】Buff: {target.name} 攻击+{attackIncrease}, 距离+{rangeIncrease}, 体力视为无限。");
        target.UpdateHealthUI();
    }

    public override void OnRemove()
    {
        // 恢复属性
        target.physicalAttack -= attackIncrease;
        target.currentAttackRange -= rangeIncrease;

        // 恢复最大体力
        target.baseData.maxHealth = originalMaxHealth;

        Debug.Log($"【魔化】Buff: {target.name} 效果结束。");

        // 【魔化】效果结束后立即死亡
        // (我们强制设置血量为0并调用OnDeath)
        if (target.currentHealth > 0)
        {
            target.currentHealth = 0;
            // 使用 target 作为 "killer"
            target.OnDeath(target);
        }
    }
}