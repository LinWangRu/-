using UnityEngine;
using System.Collections.Generic;
using System.Linq; // 确保引入 Linq 以使用 .ToList() 和 .Where()

/// <summary>
/// 负责管理附加到 PlayerCharacter 上的所有 Buff 实例。
/// (已更新: 包含全局事件广播和 Debuff 清除功能)
/// </summary>
public class BuffManager : MonoBehaviour
{
    // (*** 全局事件 ***)
    public static event System.Action<PlayerCharacter, BaseBuff> OnBuffApplied_Global;
    public static event System.Action<PlayerCharacter, BaseBuff> OnBuffRemoved_Global;

    // --- (内部状态) ---
    private PlayerCharacter owner;
    private List<BaseBuff> activeBuffs = new List<BaseBuff>();

    /// <summary>
    /// 由 PlayerCharacter 在其 Initialize 方法中调用
    /// </summary>
    public void Initialize(PlayerCharacter owner)
    {
        this.owner = owner;
        ClearAllBuffs();
    }

    /// <summary>
    /// 添加一个新Buff，并立即触发其 OnApply 效果。
    /// </summary>
    public void AddBuff(BaseBuff newBuff)
    {
        if (newBuff == null) return;

        activeBuffs.Add(newBuff);
        newBuff.OnApply();
        Debug.Log($"[BuffManager] {owner.name} 获得了Buff: {newBuff.BuffName} (持续 {newBuff.Duration} 回合)");

        // 通知所有“监听者”
        OnBuffApplied_Global?.Invoke(this.owner, newBuff);
    }

    /// <summary>
    /// 检查角色是否拥有特定名称的Buff。
    /// </summary>
    public bool HasBuff(string buffName)
    {
        return activeBuffs.Any(buff => buff.BuffName == buffName);
    }
    public T GetBuff<T>() where T : BaseBuff
    {
        if (activeBuffs == null) return null;
        return activeBuffs.FirstOrDefault(b => b is T) as T;
    }
    /// <summary>
    /// (*** ↓↓↓ 新增方法 ↓↓↓ ***)
    /// 由 PlayerCharacter 在其 Broadcast_OnRoundStart 中调用
    /// </summary>
    public System.Collections.IEnumerator Broadcast_OnRoundStart(ActionManager am)
    {
        // (使用 ToList() 确保在迭代时安全)
        List<BaseBuff> buffsToProcess = activeBuffs.ToList();
        foreach (BaseBuff buff in buffsToProcess)
        {
            if (activeBuffs.Contains(buff))
            {
                yield return buff.OnRoundStart(am);
            }
        }
    }

    /// <summary>
    // 由 PlayerCharacter 在其 Broadcast_OnRoundEnd 中调用
    /// </summary>
    public void OnRoundEnd()
    {
        List<BaseBuff> buffsToProcess = activeBuffs.ToList();

        foreach (BaseBuff buff in buffsToProcess)
        {
            if (!activeBuffs.Contains(buff))
            {
                continue;
            }

            buff.OnRoundEnd();

            if (buff.IsFinished())
            {
                Debug.Log($"[BuffManager] {owner.name} 的Buff: {buff.BuffName} 已结束。");
                OnBuffRemoved_Global?.Invoke(this.owner, buff);
                buff.OnRemove();
                activeBuffs.Remove(buff);
            }
        }
    }

    /// <summary>
    /// 由 PlayerCharacter 在其 Broadcast_OnAfterTakeDamage 中调用
    /// </summary>
    public void Broadcast_OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        List<BaseBuff> buffsToProcess = activeBuffs.ToList();
        foreach (BaseBuff buff in buffsToProcess)
        {
            if (activeBuffs.Contains(buff))
            {
                buff.OnAfterTakeDamage(attacker, finalDamage, type);
            }
        }
    }
    // (*** ↓↓↓ 在 BuffManager.cs 中添加这个新方法 ↓↓↓ ***)
    // (*** 位于 Broadcast_OnAfterTakeDamage(...) 方法之后 ***)

    /// <summary>
    /// 由 PlayerCharacter 在其 Broadcast_OnBeforeTakeDamage 中调用
    /// </summary>
    public void Broadcast_OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type)
    {
        // (使用 ToList() 确保在迭代时安全地修改列表)
        List<BaseBuff> buffsToProcess = activeBuffs.ToList();
        foreach (BaseBuff buff in buffsToProcess)
        {
            if (activeBuffs.Contains(buff))
            {
                buff.OnBeforeTakeDamage(attacker, ref damage, type);
            }
        }
    }

    /// <summary>
    /// 移除所有Buff，并触发它们的 OnRemove 效果。
    /// </summary>
    public void ClearAllBuffs()
    {
        foreach (BaseBuff buff in activeBuffs.ToList()) // (使用.ToList()确保安全移除)
        {
            OnBuffRemoved_Global?.Invoke(this.owner, buff);
            buff.OnRemove();
            activeBuffs.Remove(buff);
        }

        if (owner != null)
        {
            Debug.Log($"[BuffManager] {owner.name} 的所有Buff已被清除。");
        }
    }

    /// <summary>
    ///  移除此角色身上所有的 "Debuff"
    /// </summary>
    public void ClearAllDebuffs()
    {
        List<BaseBuff> debuffsToRemove = activeBuffs.Where(buff => buff is BaseDebuff).ToList();

        if (debuffsToRemove.Count == 0)
        {
            Debug.Log($"[BuffManager] {owner.name} 尝试清除Debuff，但没有找到。");
            return;
        }

        Debug.Log($"[BuffManager] {owner.name} 正在清除 {debuffsToRemove.Count} 个Debuff...");

        foreach (BaseBuff debuff in debuffsToRemove)
        {
            if (activeBuffs.Contains(debuff))
            {
                OnBuffRemoved_Global?.Invoke(this.owner, debuff);
                debuff.OnRemove();
                activeBuffs.Remove(debuff);
                Debug.Log($"[BuffManager] -- Debuff 已清除: {debuff.BuffName}");
            }
        }
    }

    /// <summary>
    /// (重要!) 清理所有静态事件的订阅者。
    /// </summary>
    public static void ClearAllGlobalSubscribers()
    {
        OnBuffApplied_Global = null;
        OnBuffRemoved_Global = null;
    }

    /// <summary>
    /// (新增) 统计角色身上有多少个特定名称的Buff实例 (用于“印记”计数)。
    /// </summary>
    public int CountBuffInstances(string buffName)
    {
        return activeBuffs.Count(buff => buff.BuffName == buffName);
    }

    /// <summary>
    /// (新增) 移除一个角色身上所有特定名称的Buff实例 (用于“消耗”印记)。
    /// </summary>
    public void RemoveAllBuffInstances(string buffName)
    {
        List<BaseBuff> buffsToRemove = activeBuffs
            .Where(buff => buff.BuffName == buffName)
            .ToList();

        if (buffsToRemove.Count == 0)
        {
            return;
        }

        Debug.Log($"[BuffManager] {owner.name} 正在移除 {buffsToRemove.Count} 个 {buffName} 印记...");

        foreach (BaseBuff buff in buffsToRemove)
        {
            OnBuffRemoved_Global?.Invoke(this.owner, buff);
            buff.OnRemove();
            activeBuffs.Remove(buff);
        }
    }
    /// <summary>
    /// <param name="buffName">要移除的Buff名称</param>
    /// <returns>如果成功移除了一个实例，则返回 true</returns>
    public bool RemoveBuffInstance(string buffName)
    {
        BaseBuff buffToRemove = activeBuffs.FirstOrDefault(buff => buff.BuffName == buffName);

        if (buffToRemove != null)
        {
            Debug.Log($"[BuffManager] {owner.name} 消耗了1层 {buffName}。");

            OnBuffRemoved_Global?.Invoke(this.owner, buffToRemove);

            buffToRemove.OnRemove();
            activeBuffs.Remove(buffToRemove);

            return true;
        }

        return false;
    }
}