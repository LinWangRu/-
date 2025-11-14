using UnityEngine;
using System.Collections;

/// <summary>
/// 【露娜】的技能 - 【孤舞】
/// </summary>
public class GuWu_Skill : BaseSkill
{
    // 必须是 public，以便【月轮】可以访问 
    public bool isGuWuActive = false;

    public GuWu_Skill(PlayerCharacter owner, SkillData data) : base(owner, data) { }

    /// <summary>
    /// (钩子 1) 检查队友状态，设置 isGuWuActive 标志
    /// (这个钩子必须在【月轮】的 OnRoundStart 之前被调用)
    /// (注意: 你可能需要调整 CharacterData 中技能的顺序，确保【孤舞】在【月轮】之前)
    /// </summary>
    public override IEnumerator OnRoundStart(ActionManager am)
    {
        if (owner.battleManager == null)
        {
            isGuWuActive = false;
            yield break;
        }

        // "当我方仅有自己存活时" 
        PlayerCharacter teammate = owner.battleManager.GetTeammate(owner.playerIndex); //

        if (teammate == null || teammate.currentHealth <= 0)
        {
            if (!isGuWuActive)
            {
                Debug.Log("[GuWu_Skill] 队友已阵亡，【孤舞】激活！");
                isGuWuActive = true;
            }
        }
        else
        {
            if (isGuWuActive)
            {
                Debug.Log("[GuWu_Skill] 队友存活，【孤舞】失效。");
                isGuWuActive = false;
            }
        }
        yield break;
    }

    /// <summary>
    /// (钩子 2) 接管攻击行动，使其变为真实伤害 
    /// </summary>
    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        // 仅在【孤舞】激活 且 玩家选择“攻击”时 触发
        if (!isGuWuActive || action != ActionType.Attack)
        {
            onHandled(false); // (不处理，交由标准流程)
            yield break;
        }

        // --- 【孤舞】接管攻击 ---
        Debug.Log("[GuWu_Skill] 【孤舞】接管攻击，伤害类型变为真实伤害！");
        onHandled(true); // (通知 ActionManager，此行动已被处理)

        // 1. 请求玩家选择目标 (AI 或 P0 均可)
        PlayerCharacter target = null;

        if (owner.playerIndex == 0)
        {
            // (P0) 弹出目标按钮
            yield return am.RequestTarget(owner, (t) => { target = t; }); //
        }
        else
        {
            // (AI) TODO: AI 逻辑
            // (暂用标准 AI 攻击逻辑，但这里我们只拿目标，不执行攻击)
            target = GetAI_ValidTarget(owner);
        }

        if (target == null || target.currentHealth <= 0)
        {
            Debug.Log("[GuWu_Skill] (AI) 找不到合法目标，跳过。");
            yield break; // (在 EndTurn() 之前结束协程)
        }

        // 2. 计算伤害 ("双攻取高")
        int damage = Mathf.Max(owner.physicalAttack, owner.magicalAttack);

        Debug.Log($"[GuWu_Skill] {owner.name} 对 {target.name} 造成 {damage} 点真实伤害。");

        // 3. 造成真实伤害
        // (使用 TakeCounterDamage 来施加真实伤害)
        target.TakeCounterDamage(damage, DamageType.True, owner);

        // 4. (重要) 手动广播 OnAttackHit，以触发【月神】
        owner.Broadcast_OnAttackHit(target);
    }

    /// <summary>
    /// (辅助) 供AI获取一个有效目标
    /// </summary>
    private PlayerCharacter GetAI_ValidTarget(PlayerCharacter aiActor)
    {
        System.Collections.Generic.List<PlayerCharacter> validTargets =
            new System.Collections.Generic.List<PlayerCharacter>();

        int effectiveRange = aiActor.currentAttackRange + aiActor.GetTotalAttackRangeBonus(); //

        foreach (PlayerCharacter pc in aiActor.battleManager.players)
        {
            if (pc == null || pc.currentHealth <= 0 || pc.teamIndex == aiActor.teamIndex)
                continue;

            int distance = aiActor.battleManager.GetDynamicDistance(aiActor, pc); //
            if (distance <= effectiveRange)
            {
                validTargets.Add(pc);
            }
        }

        if (validTargets.Count > 0)
        {
            return validTargets[Random.Range(0, validTargets.Count)];
        }

        return null; // 找不到目标
    }
}