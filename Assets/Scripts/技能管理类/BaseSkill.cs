using UnityEngine;
using System.Collections; // 引入协程

public struct SpecialActionUIInfo
{
    public string ActionName; // 按钮上的文本
    public string ImageName;  // Resources/Image/Button/ 文件夹下的图片名
    public bool IsValid => !string.IsNullOrEmpty(ActionName); // 检查这是否是一个有效的行动
}

/// <summary>
/// 伤害中断钩子的返回结果
/// </summary>
public struct InterruptResult
{
    public bool CancelDamage;

    public bool BypassReduction;

    public int ModifiedDamage;
}


/// <summary>
/// 技能的运行时逻辑基类 (纯C#类)
/// </summary>
public abstract class BaseSkill
{
    protected PlayerCharacter owner;
    protected SkillData data;

    public BaseSkill(PlayerCharacter owner, SkillData data)
    {
        this.owner = owner;
        this.data = data;
    }

    public T GetData<T>() where T : SkillData
    {
        return (T)data;
    }

    // --- 技能事件钩子 (Event Hooks) ---

    public virtual void OnBattleStart() { }
    /// <summary>
    /// (新增) 返回此技能在 ActionManager 上的 "特殊" 按钮的UI信息。
    /// </summary>
    public virtual SpecialActionUIInfo GetSpecialActionUIInfo()
    {
        return new SpecialActionUIInfo(); 
    }
    /// <summary>
    /// 获取由该技能提供的 "额外" 攻击距离。
    /// 这不影响 baseData.attackRange，但会影响有效攻击距离。
    /// </summary>
    public virtual int GetAttackRangeBonus() { return 0; }

    public virtual IEnumerator OnRoundStart(ActionManager am)
    {
        yield break;
    }

    public virtual IEnumerator OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        onHandled(false);
        yield break;
    }

    public virtual void OnAttackHit(PlayerCharacter target) { }

    public virtual void OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type) { }

    public virtual bool CanInterruptDamage(PlayerCharacter attacker, PlayerCharacter target, int damage) { return false; }

    public virtual IEnumerator HandleDamageInterrupt(
        PlayerCharacter attacker,
        PlayerCharacter target,
        int damage,
        DamageType type,
        ActionManager am,
        System.Action<InterruptResult> onHandledCallback)
    {
        onHandledCallback(new InterruptResult
        {
            CancelDamage = false,
            BypassReduction = false,
            ModifiedDamage = damage
        });
        yield break;
    }


    public virtual void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type) { }

    public virtual void OnOtherCharacterDeath(PlayerCharacter deceased) { }

    public virtual void OnRoundEnd() { }

    public virtual void OnActionHeal(ref int healAmount, ref PlayerCharacter target) { }

    public virtual void OnOwnerDeath() { }

    public virtual void OnOwnerHealed(int amountHealed) { }
}