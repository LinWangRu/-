using UnityEngine;
using System.Collections;

/// <summary>
/// 【优姬奥娜】的技能 - 【雪音】
/// (已修改: 为【冰盾】消耗询问添加了4秒计时器)
/// </summary>
public class XueYin_Skill : BaseSkill
{
    private XueYin_Data skillData;
    public const string BINGDUN_BUFF_NAME = "BingDun_Buff";
    private const DamageType REFLECT_DAMAGE_TYPE = DamageType.Magical;

    public XueYin_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (XueYin_Data)data;
    }
    public override void OnBattleStart()
    {
        // 订阅 BuffManager 的全局事件
        BuffManager.OnBuffApplied_Global += HandleGlobalBuffApply;

        UpdateStatusUI();
    }

    /// <summary>
    /// (事件处理器) 当全局任何Buff被施加时，此方法被调用。
    /// </summary>
    private void HandleGlobalBuffApply(PlayerCharacter target, BaseBuff buff)
    {
        if (owner.currentHealth <= 0) return;

        // (来自 优姬奥娜.txt: "场上每有1个角色进入【冰冻】时...")
        if (buff is BingDong_Debuff)
        {
            Debug.Log($"[XueYin_Skill] 监听到 {target.name} 进入了【冰冻】状态!");

            // (来自 优姬奥娜.txt: "...自身获得1个【冰盾】...")
            owner.BuffManager.AddBuff(new BingDun_Buff(owner, -1));

            // (来自 优姬奥娜.txt: "...并回复1点体力。")
            int healAmount = this.skillData.healOnFreeze;
            if (healAmount > 0)
            {
                owner.Heal(healAmount);
            }

            UpdateStatusUI();
        }
    }

    /// <summary>
    /// (重要!) 当宿主死亡时，取消订阅。
    /// </summary>
    public override void OnOwnerDeath()
    {
        BuffManager.OnBuffApplied_Global -= HandleGlobalBuffApply;
    }

    public override SpecialActionUIInfo GetSpecialActionUIInfo()
    {
        // (来自 优姬奥娜.txt: "自身每次获得行动权时，可以选择获得1个【冰盾】")
        return new SpecialActionUIInfo
        {
            ActionName = "冰盾",
            ImageName = "冰盾"
        };
    }

    public override IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        if (action != ActionType.Special)
        {
            onHandled(false);
            yield break;
        }

        // 获得【冰盾】
        owner.BuffManager.AddBuff(new BingDun_Buff(owner, -1));
        UpdateStatusUI();

        onHandled(true);
        yield break;
    }

    /// <summary>
    /// 更新状态UI，显示【冰盾】层数
    /// </summary>
    private void UpdateStatusUI()
    {
        if (owner.statusTextUI == null) return;
        int currentStacks = owner.BuffManager.CountBuffInstances(BINGDUN_BUFF_NAME);

        if (currentStacks > 0)
        {
            owner.statusTextUI.text = $"【冰盾】: {currentStacks} 层";
        }
        else
        {
            owner.statusTextUI.text = "";
        }
    }

    /// <summary>
    /// 消耗一层【冰盾】并更新UI
    /// </summary>
    private bool ConsumeShield()
    {
        bool success = owner.BuffManager.RemoveBuffInstance(BINGDUN_BUFF_NAME);

        if (success)
        {
            UpdateStatusUI();
        }
        return success;
    }

    /// <summary>
    /// 检查是否可以触发【冰盾】中断
    /// </summary>
    public override bool CanInterruptDamage(PlayerCharacter attacker, PlayerCharacter target, int damage)
    {
        // (来自 优姬奥娜.txt: "若自身拥有【冰盾】")
        return target == owner &&
               damage > 0 &&
               owner.BuffManager.HasBuff(BINGDUN_BUFF_NAME);
    }

    /// <summary>
    /// 处理【冰盾】的中断（消耗、减伤、反击）
    /// </summary>
    public override IEnumerator HandleDamageInterrupt(
        PlayerCharacter attacker,
        PlayerCharacter target,
        int damage,
        DamageType type,
        ActionManager am,
        System.Action<InterruptResult> onHandledCallback)
    {
        // (来自 优姬奥娜.txt: "自身受到非真实伤害时")
        if (type == DamageType.True)
        {
            onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = false, ModifiedDamage = damage });
            yield break;
        }

        bool useSkill = false; // (默认值为 false)

        // (来自 优姬奥娜.txt: "则可以消耗一层【冰盾】")

        // 1. 决策 (AI vs Player)
        if (owner.playerIndex == 0) // P0 真人玩家
        {
            string query = $"是否消耗1层【冰盾】\n(格挡 {damage} 点伤害)?";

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
            Debug.Log($"[中断] AI {owner.name} 自动同意使用【冰盾】。");
            useSkill = true;
            yield return new WaitForSeconds(0.5f);
        }

        // 2. 执行
        if (useSkill)
        {
            // (来自 优姬奥娜.txt: "消耗一层【冰盾】")
            bool consumed = ConsumeShield();

            if (!consumed)
            {
                Debug.LogWarning($"[XueYin_Skill] {owner.name} 尝试消耗【冰盾】失败!");
                onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = false, ModifiedDamage = damage });
                yield break;
            }

            Debug.Log($"[XueYin_Skill] {owner.name} 消耗【冰盾】!");

            // (来自 优姬奥娜.txt: "减少受到伤害的50%（向下取整）")
            int originalDamage = damage;
            float reductionPercent = this.skillData.damageReductionPercent / 100.0f;
            int reducedAmount = (int)Mathf.Floor(originalDamage * reductionPercent);
            int finalDamage = originalDamage - reducedAmount;

            // (来自 优姬奥娜.txt: "并对伤害来源其施造成等额的法术伤害")
            int reflectDamage = reducedAmount;
            if (attacker != null && attacker.currentHealth > 0)
            {
                Debug.Log($"[XueYin_Skill] 【冰盾】反弹 {reflectDamage} 点伤害给 {attacker.name}!");
                owner.battleManager.ProcessCounterDamage(owner, attacker, reflectDamage);
            }

            onHandledCallback(new InterruptResult
            {
                CancelDamage = false,
                BypassReduction = false,
                ModifiedDamage = finalDamage
            });
        }
        else
        {
            Debug.Log($"[中断] {owner.name} 选择不发动【冰盾】。");
            onHandledCallback(new InterruptResult { CancelDamage = false, BypassReduction = false, ModifiedDamage = damage });
        }
    }
}