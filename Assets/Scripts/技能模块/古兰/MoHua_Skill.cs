using UnityEngine;

public class MoHua_Skill : BaseSkill
{
    private MoHua_Data skillData;
    private bool moHuaUsed = false;

    public MoHua_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (MoHua_Data)data;
    }

    // 钩子：受到伤害后
    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        // 自身受到致命伤时
        if (owner.currentHealth <= 0 && !moHuaUsed)
        {
            moHuaUsed = true;
            Debug.Log("【魔化】触发!");

            // 1. 阻止死亡 (至少有1点血量)
            owner.currentHealth = 1;

            // 2. 更新状态UI
            if (owner.statusTextUI != null)
            {
                owner.statusTextUI.text = "【魔化】启动！";
            }

            // 3. 添加Buff
            var moHuaBuff = new MoHua_Buff(
                owner,
                skillData.buffDuration,
                skillData.physicalAttackIncrease,
                skillData.attackRangeIncrease,
                skillData.infiniteHealthProxy,
                owner.baseData.maxHealth // 传入原始的最大体力值
            );

            owner.BuffManager.AddBuff(moHuaBuff);

            // 4. 更新UI (Buff的OnApply会设置血量，这里刷新)
            owner.UpdateHealthUI();
        }
    }
}