using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.Linq;

[RequireComponent(typeof(BuffManager))]
public class PlayerCharacter : MonoBehaviour
{
    [Header("引用")]
    public CharacterData baseData;
    public BattleManager battleManager;

    [Header("状态")]
    public int playerIndex;
    public int teamIndex;
    public TextMeshProUGUI healthTextUI;
    public TextMeshProUGUI statusTextUI;

    public int currentHealth;
    // (*** 修复Bug 2: 新增实例变量 ***)
    public int currentMaxHealth;
    public int currentActionHealAmount;
    public List<ActionType> currentAvailableActions;

    public int physicalAttack;
    public int magicalAttack;
    public int physicalDefense;
    public int magicalDefense;
    public int currentAttackRange;

    public bool IsAtFullHealth
    {
        get
        {
            // (*** 修复Bug 2: 读取实例变量 ***)
            if (currentMaxHealth <= 0) return false;
            return currentHealth >= currentMaxHealth;
        }
    }
    private List<BaseSkill> skills = new List<BaseSkill>();
    public BuffManager BuffManager { get; private set; }


    public T GetSkill<T>() where T : BaseSkill
    {
        if (skills == null) return null;
        return skills.FirstOrDefault(s => s is T) as T;
    }


    // 角色初始化
    public void Initialize(CharacterData data, BattleManager manager, int index, int team, TextMeshProUGUI healthTextUI, TextMeshProUGUI statusTextUI)
    {
        baseData = data;
        battleManager = manager;
        playerIndex = index;
        teamIndex = team;

        this.healthTextUI = healthTextUI;
        this.statusTextUI = statusTextUI;
        if (this.statusTextUI != null) this.statusTextUI.text = "";

        // (*** 修复Bug 2: 完整复制数据到实例变量 ***)
        currentHealth = data.initialHealth;
        currentMaxHealth = data.maxHealth; // <-- 新增
        currentActionHealAmount = data.actionHealAmount; // <-- 新增
        currentAvailableActions = new List<ActionType>(data.availableActions); // <-- 新增 (创建新List)

        physicalAttack = data.physicalAttack;
        magicalAttack = data.magicalAttack;
        physicalDefense = data.physicalDefense;
        magicalDefense = data.magicalDefense;
        currentAttackRange = data.attackRange;

        gameObject.name = $"Player {playerIndex} ({baseData.characterName})";

        BuffManager = GetComponent<BuffManager>();
        BuffManager.Initialize(this);

        skills.Clear();
        foreach (SkillData skillData in baseData.characterSkills)
        {
            if (skillData != null)
            {
                AddSkill(skillData);
            }
        }

        UpdateHealthUI();
    }

    public void UpdateHealthUI()
    {
        if (healthTextUI == null) return;

        if (currentHealth <= 0)
        {
            healthTextUI.text = "KO";
        }
        else
        {
            // (*** 修复Bug 2: 读取实例变量 ***)
            string maxHPStr = (currentMaxHealth <= 0) ? "∞" : currentMaxHealth.ToString();
            healthTextUI.text = $"{currentHealth} / {maxHPStr}";
        }
    }

    // (*** 修复Bug 1: 新增方法 ***)
    /// <summary>
    /// (供【独勇】调用) 移除一个技能
    /// </summary>
    public void RemoveSkill(BaseSkill skillToRemove)
    {
        if (skillToRemove != null && skills.Contains(skillToRemove))
        {
            Debug.Log($"[PlayerCharacter] 移除了技能: {skillToRemove.GetData<SkillData>().skillName}");
            skills.Remove(skillToRemove);
        }
    }

    // (*** 修复Bug 1: 新增辅助方法 ***)
    /// <summary>
    /// (供【独勇】调用) 按类型移除一个技能
    /// </summary>
    public void RemoveSkill<T>() where T : BaseSkill
    {
        BaseSkill skill = GetSkill<T>();
        if (skill != null)
        {
            RemoveSkill(skill);
        }
        else
        {
            Debug.LogWarning($"[PlayerCharacter] 尝试移除技能 {typeof(T).Name}，但未找到。");
        }
    }


    /// <summary>
    /// 动态向该角色添加一个新技能
    /// </summary>
    public void AddSkill(SkillData skillData)
    {
        if (skillData == null) return;

        BaseSkill newSkill = skillData.CreateSkill(this);
        skills.Add(newSkill);

        newSkill.OnBattleStart();
    }
    public bool HasSkill(SkillData dataToFind)
    {
        if (dataToFind == null) return false;
        foreach (BaseSkill skill in skills)
        {
            if (skill.GetData<SkillData>() == dataToFind)
            {
                return true;
            }
        }
        return false;
    }
    /// <summary>
    /// 检查所有技能，获取 "特殊" 按钮的UI信息 (供 ActionManager 调用)
    /// </summary>
    public SpecialActionUIInfo GetSpecialActionUIInfo()
    {
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            // 1. 询问技能："你的UI信息是什么？"
            SpecialActionUIInfo info = skill.GetSpecialActionUIInfo(); //

            // 2. 检查是否返回了有效信息
            if (info.IsValid)
            {
                return info; // 找到了！立即返回
            }
        }
        return new SpecialActionUIInfo();
    }
    /// <summary>
    /// 汇总所有技能提供的额外攻击距离
    /// </summary>
    public int GetTotalAttackRangeBonus()
    {
        int bonus = 0;
        // (使用副本以防万一)
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            bonus += skill.GetAttackRangeBonus();
        }
        return bonus;
    }

    /// <summary>
    /// 修改角色的最大体力值
    /// </summary>
    public void ModifyMaxHealth(int amount)
    {
        // (*** 修复Bug 2: 修改实例变量 ***)
        currentMaxHealth = Mathf.Max(1, currentMaxHealth + amount);

        if (amount < 0)
        {
            currentHealth = Mathf.Min(currentHealth, currentMaxHealth);
        }

        Debug.Log($"[ModifyMaxHealth] {name} 的最大体力变为 {currentMaxHealth}");
        UpdateHealthUI();
    }


    public IEnumerator TakeDamage(int damage, DamageType type, PlayerCharacter attacker, System.Action<bool> onAttackLandedCallback)
    {
        if (currentHealth <= 0)
        {
            onAttackLandedCallback(false);
            yield break;
        }

        // 1. 检查中断
        InterruptResult interruptResult = new InterruptResult();

        yield return StartCoroutine(battleManager.CheckForDamageInterrupt(
            attacker,
            this,
            damage,
            type,
            (r) => {
                interruptResult = r;
            }
        ));

        damage = interruptResult.ModifiedDamage;

        // 2. 检查中断结果：取消
        if (interruptResult.CancelDamage)
        {
            Debug.Log($"[TakeDamage] {name} 的伤害被中断 (技能取消)。");
            onAttackLandedCallback(false);
            yield break;
        }

        // 3. 检查中断结果：绕过
        if (interruptResult.BypassReduction)
        {
            Debug.Log($"[TakeDamage] {name} 闪避失败，跳过常规减伤，受到100%伤害。");
        }
        else
        {
            // 4. 正常流程: OnBeforeTakeDamage (护盾, 常规减伤)
            Broadcast_OnBeforeTakeDamage(attacker, ref damage, type);

            // 5. 正常流程: 计算防御
            if (type == DamageType.Physical)
            {
                damage = Mathf.Max(0, damage - physicalDefense);
            }
            else if (type == DamageType.Magical)
            {
                damage = Mathf.Max(0, damage - magicalDefense);
            }
        }

        // 6. 造成伤害和后续
        int finalDamage = Mathf.Max(0, damage);

        //用于浮动文本显示
        if (finalDamage > 0 && FloatingTextManager.Instance != null)
        {
            FloatingTextManager.FloatingTextType textType = (type == DamageType.Physical)
                ? FloatingTextManager.FloatingTextType.Physical
                : FloatingTextManager.FloatingTextType.Magical;

            FloatingTextManager.Instance.ShowFloatingText(this, finalDamage, textType);
        }
       
        currentHealth -= finalDamage;
        Debug.Log($"[TakeDamage] {name} 受到 {finalDamage} {type} 伤害 (来自 {attacker.name})。剩余 {currentHealth}");

        UpdateHealthUI();

        // 7. 触发 OnAfterTakeDamage (血祭, 复活等)
        Broadcast_OnAfterTakeDamage(attacker, finalDamage, type);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDeath(attacker);
        }

        onAttackLandedCallback(true);
    }


    public void TakeCounterDamage(int amount, DamageType type, PlayerCharacter attacker)
    {
        if (currentHealth <= 0) return;
        ///伤害减免优先级高过普通的防御效果
        Broadcast_OnBeforeTakeDamage(attacker, ref amount, type);

        int finalDamage = Mathf.Max(0, amount);
        //战斗文本显示
        if (finalDamage > 0 && FloatingTextManager.Instance != null)
        {
            // (根据传入的 'type' 动态决定颜色)
            FloatingTextManager.FloatingTextType textType;
            switch (type)
            {
                case DamageType.Physical:
                    textType = FloatingTextManager.FloatingTextType.Physical;
                    break;
                case DamageType.Magical:
                    textType = FloatingTextManager.FloatingTextType.Magical; // (优姬奥娜的反伤会显示紫色)
                    break;
                case DamageType.True:
                default:
                    textType = FloatingTextManager.FloatingTextType.True; // (例如【月神】或【孤舞】的真实伤害)
                    break;
            }

            FloatingTextManager.Instance.ShowFloatingText(this, finalDamage, textType);
        }
        currentHealth -= finalDamage;
        Debug.Log($"[反击伤害] {attacker.name} 对 {this.name} 造成 {finalDamage} 点 {type} 伤害");

        UpdateHealthUI();

        Broadcast_OnAfterTakeDamage(attacker, finalDamage, type);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDeath(attacker);
        }
    }

    // 治疗逻辑
    public void Heal(int amount)
    {
        if (amount <= 0) return;
        if (currentHealth <= 0) return;
        //战斗文本显示
        if (FloatingTextManager.Instance != null)
        {
            FloatingTextManager.Instance.ShowFloatingText(this, amount, FloatingTextManager.FloatingTextType.Heal);
        }

        int maxHP = (currentMaxHealth <= 0) ? int.MaxValue : currentMaxHealth;

        currentHealth = Mathf.Min(currentHealth + amount, maxHP);
        Debug.Log($"{name} 回复了 {amount} 点体力，当前体力: {currentHealth}");

        UpdateHealthUI();
        Broadcast_OnOwnerHealed(amount);
    }

    public virtual void OnDeath(PlayerCharacter killer)
    {
        UpdateHealthUI();
        Debug.Log($"{name} 被 {killer.name} 击败了！");
        Broadcast_OnOwnerDeath();
        BuffManager.ClearAllBuffs();
        battleManager.Broadcast_OnCharacterDeath(this);
        gameObject.SetActive(false);
    }

    // --- 事件广播方法 (以下无改动) ---
    public void Broadcast_OnAttackHit(PlayerCharacter target)
    {
        Debug.Log($"[阶段] {name}: OnAttackHit (目标: {target.name})");
        foreach (BaseSkill skill in skills)
        {
            skill.OnAttackHit(target);
        }
    }
    public void Broadcast_OnRoundEnd()
    {
        Debug.Log($"[阶段] {name}: OnRoundEnd");
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            skill.OnRoundEnd();
        }
        BuffManager.OnRoundEnd();
    }
    public void Broadcast_OnActionHeal(ref int healAmount, ref PlayerCharacter target)
    {
        Debug.Log($"[阶段] {name}: OnActionHeal (目标: {target.name})");
        foreach (BaseSkill skill in skills)
        {
            skill.OnActionHeal(ref healAmount, ref target);
        }
    }

    public void Broadcast_OnOtherCharacterDeath(PlayerCharacter deceased)
    {
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            skill.OnOtherCharacterDeath(deceased);
        }
    }

    public IEnumerator Broadcast_OnActionChoice(ActionType action, ActionManager am, System.Action<bool> onHandled)
    {
        bool wasHandled = false;
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            bool skillHandledAction = false;
            yield return skill.OnActionChoice(action, am, (handled) => {
                skillHandledAction = handled;
            });

            if (skillHandledAction)
            {
                wasHandled = true;
                break;
            }
        }
        onHandled(wasHandled);
    }

    public IEnumerator Broadcast_OnRoundStart(ActionManager am)
    {
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            yield return skill.OnRoundStart(am);
        }
        yield return BuffManager.Broadcast_OnRoundStart(am);
    }

    public void Broadcast_OnBeforeTakeDamage(PlayerCharacter attacker, ref int damage, DamageType type)
    {
        BuffManager.Broadcast_OnBeforeTakeDamage(attacker, ref damage, type);

        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            skill.OnBeforeTakeDamage(attacker, ref damage, type);
        }
    }

    public void Broadcast_OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            skill.OnAfterTakeDamage(attacker, finalDamage, type);
        }

        BuffManager.Broadcast_OnAfterTakeDamage(attacker, finalDamage, type);
    }

    public BaseSkill CheckForDamageInterrupt(PlayerCharacter attacker, PlayerCharacter target, int damage)
    {
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            if (skill.CanInterruptDamage(attacker, target, damage))
            {
                return skill; // 找到了！
            }
        }
        return null;
    }
    public void Broadcast_OnOwnerDeath()
    {
        // (使用副本以防修改)
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            skill.OnOwnerDeath(); 
        }
    }
    /// <summary>
    /// (新增) 广播 "自身被治疗" 事件
    /// </summary>
    public void Broadcast_OnOwnerHealed(int amountHealed)
    {
        // (使用副本以防修改)
        List<BaseSkill> skillsToNotify = new List<BaseSkill>(skills);
        foreach (BaseSkill skill in skillsToNotify)
        {
            skill.OnOwnerHealed(amountHealed);
        }

        // (BuffManager 也可以有这个钩子，如果需要的话)
        // BuffManager.Broadcast_OnOwnerHealed(amountHealed);
    }
}