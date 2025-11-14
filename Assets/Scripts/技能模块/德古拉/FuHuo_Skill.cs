using UnityEngine;

public class FuHuo_Skill : BaseSkill
{
    private FuHuo_Data skillData; // 使用具体的数据类型
    private bool resurrectionUsed = false;

    public FuHuo_Skill(PlayerCharacter owner, FuHuo_Data data) : base(owner, data)
    {
        this.skillData = data;
    }

    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        // 检查是否在这次伤害后死亡，且技能未使用
        if (owner.currentHealth <= 0 && !resurrectionUsed)
        {
            resurrectionUsed = true;
            Debug.Log("【复活】触发!");

            if (owner.statusTextUI != null)
            {
                owner.statusTextUI.text = "技能【复活】成功触发";
            }

            owner.currentHealth = skillData.reviveHealth;
            Debug.Log($"{owner.name} 回复体力至 {owner.currentHealth}");

            owner.UpdateHealthUI(); //

            FuHuo_Buff buff = new FuHuo_Buff(
                owner,
                skillData.buffDuration,      // 持续5轮 
                skillData.buffAttackIncrease // 攻击力+1 
            );

            // 使用 BuffManager 来添加 Buff
            owner.BuffManager.AddBuff(buff);
        }
    }
}