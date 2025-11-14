using UnityEngine;
using System.Collections; // 引入协程

public class KangKai_Skill : BaseSkill
{
    public KangKai_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        // (构造函数不变)
    }

    /// <summary>
    /// 实现了新的 OnActionChoice 钩子
    /// (已修改: 使用 RequestConfirmWithTimer)
    /// </summary>
    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        // 1. 检查是否是 "Heal" 动作
        if (action != ActionType.Heal)
        {
            onHandled(false); // 不是Heal，我不处理
            yield break;
        }

        // 2. 检查队友是否存活
        PlayerCharacter teammate = owner.battleManager.GetTeammate(owner.playerIndex);
        if (teammate == null || teammate.currentHealth <= 0)
        {
            onHandled(false); // 队友死了，我不处理 (将执行标准治疗)
            yield break;
        }

        // --- 满足条件，开始处理 ---
        bool useKangKai = false; // (默认值为 false)

        // 3. 区分玩家和AI
        if (owner.playerIndex == 0) // P0 真人玩家
        {
            // (*** 核心修改：调用新方法 ***)
            string query = "是否发动【慷慨】?\n(是: 2人各回1 / 否: 自己回2)";

            // (使用4秒计时器, 超时默认 false, 结束后清空 statusTextUI)
            yield return am.RequestConfirmWithTimer(
                query,
                4.0f,
                false,
                owner.statusTextUI,
                (result) => {
                    useKangKai = result;
                }
            );
        }
        else // AI 玩家
        {
            // AI 决策: 如果队友没满血，就用【慷慨】
            if (!teammate.IsAtFullHealth)
            {
                useKangKai = true;
            }
        }


        // 4. 根据决策执行动作
        if (useKangKai)
        {
            // 玩家或AI决定使用【慷慨】
            Debug.Log($"[KangKai_Skill] {owner.name} 发动【慷慨】");
            KangKai_Data skillData = (KangKai_Data)this.data;

            owner.Heal(skillData.selfHealAmount);
            teammate.Heal(skillData.teamHealAmount);

            onHandled(true); // 告诉 ActionManager: "我处理了，你不用管了"
        }
        else
        {
            // 玩家或AI决定不使用 (或超时)
            Debug.Log($"[KangKai_Skill] {owner.name} 选择不发动【慷慨】");
            onHandled(false); // 告诉 ActionManager: "我没处理，你来执行标准治疗"
        }
    }
}