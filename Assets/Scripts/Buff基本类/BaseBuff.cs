using UnityEngine;

public abstract class BaseBuff
{
    public string BuffName { get; protected set; }
    public int Duration { get; protected set; }
    protected PlayerCharacter target;

    public BaseBuff(PlayerCharacter target, int duration)
    {
        this.target = target;
        this.Duration = duration;
    }

    // Buff生效时
    public abstract void OnApply();
    // 在宿主的回合开始时调用 (由 BuffManager 广播)
    /// (使用协程以支持 "等待N秒" 的UI效果)
    /// </summary>
    public virtual System.Collections.IEnumerator OnRoundStart(ActionManager am)
    {
        yield break;
    }
    // Buff移除时
    public abstract void OnRemove();
 

    // 每回合结束时调用 (由BuffManager调用)
    public virtual void OnRoundEnd()
    {
        if (Duration > 0)
        {
            Duration--;
        }
    }

    /// <summary>
    /// 在宿主受到伤害 *之后* 被调用 (在计算完伤害之后)
    /// (由 BuffManager 广播)
    /// </summary>
    public virtual void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type) { }
    /// <summary>
    /// 在宿主受到伤害 *之前* 被调用 (在计算防御和减伤之前)
    /// (由 BuffManager 广播)
    /// </summary>
    public virtual void OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type) { }
    // 检查Buff是否结束
    public virtual bool IsFinished()
    {
        return Duration <= 0;
    }


}