using UnityEngine;
using System.Collections; // 引入协程

public class JiuJi_Skill : BaseSkill
{
    private JiuJi_Data skillData;

    public JiuJi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (JiuJi_Data)data;
    }

    /// <summary>
    /// 钩子：(由 PlayerCharacter.Broadcast_OnRoundStart 调用)
    /// (已修改: 使用 RequestConfirmWithTimer)
    /// </summary>
    public override IEnumerator OnRoundStart(ActionManager am)
    {
        // 1. 查找队友
        PlayerCharacter teammate = owner.battleManager.GetTeammate(owner.playerIndex);

        // 2. 检查队友是否存在且存活
        if (teammate == null || teammate.currentHealth <= 0)
        {
            yield break; // 队友不存在或已死亡
        }

        // 3. 检查条件 (比队友血高，且自己血量足够支付成本)
        bool conditionMet = (owner.currentHealth >= teammate.currentHealth);
        bool canPayCost = (owner.currentHealth > skillData.healthCost);

        if (conditionMet && canPayCost)
        {
            bool useSkill = false; // (默认值为 false)

            // 4. 决策 (AI vs Player)
            if (owner.playerIndex == 0) // P0 真人玩家
            {
                string query = $"是否发动【救济】?\n(消耗{skillData.healthCost}点体力, 令 {teammate.name} 回复{skillData.teamHealAmount}点体力)";

                // (*** 核心修改：调用新方法 ***)
                // (使用4秒计时器, 超时默认 false, 结束后清空 statusTextUI)
                yield return am.RequestConfirmWithTimer(
                    query,
                    4.0f,
                    false,
                    owner.statusTextUI,
                    (result) => {
                        useSkill = result;
                    }
                );
            }
            else // AI 玩家
            {
                // AI 决策: 如果队友没满血，就发动
                if (!teammate.IsAtFullHealth)
                {
                    useSkill = true;
                }
                Debug.Log($"[JiuJi_Skill] AI {owner.name} 决策: {useSkill}");
                yield return new WaitForSeconds(0.5f); // 假装思考
            }

            // 5. 执行
            if (useSkill)
            {
                Debug.Log($"[JiuJi_Skill] {owner.name} 发动【救济】！");

                // 支付代价
                owner.TakeCounterDamage(skillData.healthCost, DamageType.True, owner);

                // 治疗队友
                teammate.Heal(skillData.teamHealAmount);
            }
        }
    }
}