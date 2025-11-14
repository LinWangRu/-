using UnityEngine;

/// <summary>
/// 【同心】技能逻辑
/// </summary>
public class TongXin_Skill : BaseSkill
{
    private TongXin_Data skillData;
    private const int MASTER_INDEX = 0; // 帕皮特尔(P0) 的索引

    public TongXin_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (TongXin_Data)data;
    }

    /// <summary>
    /// 钩子：当宿主 (帕皮特 P4) 死亡时
    /// </summary>
    public override void OnOwnerDeath()
    {
        // "自身死亡时，会令【帕皮提尔】回复1点体力" 

        PlayerCharacter master = owner.battleManager.players[MASTER_INDEX];

        if (master != null && master.currentHealth > 0)
        {
            Debug.Log($"【同心】: 帕皮特(P4)死亡，帕皮特尔(P0) 回复 {skillData.healMasterAmount} 体力。");
            master.Heal(skillData.healMasterAmount);
        }
    }

    /// <summary>
    /// 钩子：当 *其他* 角色死亡时
    /// </summary>
    public override void OnOtherCharacterDeath(PlayerCharacter deceased)
    {

        // 1. 检查死亡的是否是 帕皮特尔(P0)
        if (deceased.playerIndex == MASTER_INDEX)
        {
            // 2. 检查 帕皮特(P4) 自己是否还活着
            if (owner.currentHealth <= 0)
            {
                return;
            }

            Debug.Log("【同心】: 帕皮特尔(P0)死亡, 帕皮特(P4)随之死亡。");

            // 立即杀死 帕皮特(P4)。
            // 我们使用 TakeCounterDamage 作为一种 "无法闪避/中断" 的
            // 真实伤害来确保P4死亡。
            // (我们把 P0 (deceased) 作为伤害来源)
            owner.TakeCounterDamage(9999, DamageType.True, deceased);
        }
    }
}