using UnityEngine;
using System.Collections;

public class ChongFeng_Skill : BaseSkill
{
    private ChongFeng_Data skillData;
    private const string CHONGFENG_BUFF_NAME = "ChongFeng_Buff";
    private RPSDuelManager duelManager; //  引用1v1猜拳器

    public ChongFeng_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (ChongFeng_Data)data;
    }

    public override void OnBattleStart()
    {
        if (owner.battleManager != null)
        {
            duelManager = owner.battleManager.GetComponentInChildren<RPSDuelManager>(true);
        }
        if (duelManager == null)
        {
            Debug.LogError("【冲锋】: 未能找到 RPSDuelManager!");
        }
    }

    // --- 1. 特殊行动逻辑 ---

    /// <summary>
    /// (新增) 覆盖基类方法，提供冲锋按钮的UI信息
    /// </summary>
    public override SpecialActionUIInfo GetSpecialActionUIInfo()
    {
        // "自身处于【冲锋】状态时，无法进行【冲锋】操作。"
        if (owner.BuffManager.HasBuff(CHONGFENG_BUFF_NAME))
        {
            return new SpecialActionUIInfo(); // Buff 存在, 不显示按钮
        }

        // Buff 不存在, 显示按钮
        // *** 这现在是唯一的真相来源 ***
        return new SpecialActionUIInfo
        {
            ActionName = "冲锋", //
            ImageName = "冲锋"  
        };
    }


    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        // 我们只关心 "Special" 行动
        if (action != ActionType.Special)
        {
            onHandled(false);
            yield break;
        }

        // (安全检查)
        if (owner.BuffManager.HasBuff(CHONGFENG_BUFF_NAME))
        {
            onHandled(false);
            yield break;
        }

        // "可以获得【冲锋】状态"
        Debug.Log($"[ChongFeng_Skill] {owner.name} 发动【冲锋】!");

        // 创建并添加Buff。我们给一个-1的持续时间，表示“无限”，直到被移除。
        ChongFeng_Buff buff = new ChongFeng_Buff(owner, -1, skillData.attackBonus);
        owner.BuffManager.AddBuff(buff);

        onHandled(true); 
        yield break;
    }


    public override bool CanInterruptDamage(PlayerCharacter attacker, PlayerCharacter target, int damage)
    {
        // 触发条件:
        return target == owner &&
               attacker != owner &&
               owner.BuffManager.HasBuff(CHONGFENG_BUFF_NAME);
    }

    public override IEnumerator HandleDamageInterrupt(
        PlayerCharacter attacker,
        PlayerCharacter target,
        int damage,
        DamageType type,
        ActionManager am,
        System.Action<InterruptResult> onHandledCallback)
    {
        Debug.Log($"[ChongFeng_Skill] {owner.name} 处于【冲锋】状态，与 {attacker.name} 强制猜拳!");

        if (duelManager == null)
        {
            Debug.LogError("【冲锋】: RPSDuelManager 为 null!");
            onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = false, ModifiedDamage = damage });
            yield break;
        }

        bool duelWon = false;
        duelManager.gameObject.SetActive(true);
        yield return duelManager.RunDuel(owner, attacker, (a_wins) => {
            duelWon = a_wins;
        });
        duelManager.gameObject.SetActive(false);

        if (duelWon)
        {
            // “若自身赢，则免疫该次攻击”
            Debug.Log($"[ChongFeng_Skill] {owner.name} 猜拳胜利! 免疫伤害!");
            onHandledCallback(new InterruptResult
            {
                CancelDamage = true,
                BypassReduction = false,
                ModifiedDamage = damage
            });
        }
        else
        {

            Debug.Log($"[ChongFeng_Skill] {owner.name} 猜拳失败! 受到全额伤害!");
            onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = true, ModifiedDamage = damage });
        }
    }
}