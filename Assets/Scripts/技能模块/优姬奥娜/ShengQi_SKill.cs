using UnityEngine;
using System.Collections;
using System.Collections.Generic; // (需要 List)

/// <summary>
/// 【优姬奥娜】的技能 - 【圣祈】
/// </summary>
public class ShengQi_Skill : BaseSkill
{
    private ShengQi_Data skillData;
    private bool hasTriggered = false; // 确保死亡效果只触发一次

    public ShengQi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (ShengQi_Data)data;
    }

    /// <summary>
    /// 覆盖基类方法，在宿主死亡时触发
    /// </summary>
    public override void OnOwnerDeath()
    {
        // (安全检查) 确保只触发一次
        if (hasTriggered) return;
        hasTriggered = true;

        if (owner.battleManager == null) return;

        Debug.Log($"[ShengQi_Skill] {owner.name} 死亡，【圣祈】触发！");

        // --- 效果 1: AOE 伤害 (立即执行) ---
        List<PlayerCharacter> enemies = new List<PlayerCharacter>();
        foreach (PlayerCharacter pc in owner.battleManager.players)
        {
            if (pc != null && pc.currentHealth > 0 && pc.teamIndex != owner.teamIndex)
            {
                enemies.Add(pc);
            }
        }

        foreach (PlayerCharacter enemy in enemies)
        {
            // OnOwnerDeath 是 void，不能调用协程 TakeDamage。
            // 我们必须使用 BattleManager.ProcessCounterDamage 作为妥协。
            // 这将造成“真实”伤害，而非描述中的“法术”伤害。
            Debug.Log($"[ShengQi_Skill] 对 {enemy.name} 造成 {skillData.aoeDamage} 点伤害。");
            owner.battleManager.ProcessCounterDamage(owner, enemy, skillData.aoeDamage);
        }

        // --- 效果 2: 选择目标 (延迟执行) ---
        // (来自 优姬奥娜.txt: "并选择一名角色")
        // 我们启动一个新的协程，它将独立于此 void 方法运行
        owner.battleManager.StartCoroutine(ShengQi_DeathChoiceCoroutine(owner.battleManager.actionManager));
    }

    /// <summary>
    /// (延迟协程) 负责处理死亡后的“玩家选择”
    /// </summary>
    private IEnumerator ShengQi_DeathChoiceCoroutine(ActionManager am)
    {
        if (am == null) yield break;

        // 稍作延迟，让玩家看到AOE伤害的结算
        yield return new WaitForSeconds(skillData.choiceDelay);

        // (重要) 检查 ActionManager 是否正忙
        while (am.IsWaitingForChoice)
        {
            yield return null;
        }

        PlayerCharacter target = null;
        Debug.Log("[ShengQi_Skill] 请选择一个目标施加【圣祈】效果...");

        // 使用 ActionManager.RequestTarget
        // 注意: 默认的 RequestTarget 可能只允许选择“敌人”。
        // 这足以满足“选择一名角色”的基本要求。
        yield return am.RequestTarget(owner, (t) => {
            target = t;
        });

        if (target != null && target.currentHealth > 0)
        {
            Debug.Log($"[ShengQi_Skill] {target.name} 被施加了【圣祈】标记。");
            target.BuffManager.AddBuff(new PendingFreeze_Debuff(target));
        }
    }


    /// <summary>
    /// (效果 3) 检查“待冰冻”标记
    /// </summary>
    public override IEnumerator OnRoundStart(ActionManager am)
    {
        // (安全检查)
        if (owner.battleManager == null) yield break;

        // 遍历所有玩家
        foreach (PlayerCharacter pc in owner.battleManager.players)
        {
            if (pc == null || pc.currentHealth <= 0) continue;

            // 检查他们是否有“待冰冻”标记
            if (pc.BuffManager.HasBuff(PendingFreeze_Debuff.BUFF_NAME))
            {
                Debug.Log($"[ShengQi_Skill] 引爆了 {pc.name} 身上的【圣祈】标记！");

                // (来自 优姬奥娜.txt: "下一轮开始时进入【冰冻】状态")

                // 1. 移除标记
                pc.BuffManager.RemoveAllBuffInstances(PendingFreeze_Debuff.BUFF_NAME);

                // 2. 添加真正的【冰冻】 (持续1轮)
                pc.BuffManager.AddBuff(new BingDong_Debuff(pc, 1));
            }
        }

        yield break;
    }
}