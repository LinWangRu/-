using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 【血脉】技能
/// (已修改: 添加了扣除体力上限的逻辑)
/// </summary>
public class XueMai_Skill : BaseSkill
{
    private XueMai_Data skillData;

    // (来自 沃夫.txt: "自身失去两点体力上限")
    private const int MAX_HEALTH_LOSS = -2;

    public XueMai_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (XueMai_Data)data;
    }

    public override void OnBattleStart()
    {
        UpdateStatusUI();
    }

    // 钩子：当【其他角色】死亡时
    public override void OnOtherCharacterDeath(PlayerCharacter deceased)
    {
        Debug.Log($"【血脉】: {deceased.name} 死亡, {owner.name} 失去 {Mathf.Abs(MAX_HEALTH_LOSS)} 点体力上限。");

        // 调用 PlayerCharacter 的方法
        // 这个方法已经包含了“如果当前体力>最大体力，则重置”的逻辑
        owner.ModifyMaxHealth(MAX_HEALTH_LOSS);


        // 检查还剩下哪些技能没选
        List<SkillData> availableChoices = GetAvailableChoices();

        // 如果已经没有可用的技能了 (或者数据没配)，则返回
        if (availableChoices.Count == 0)
        {
            return;
        }

        Debug.Log($"【血脉】: {owner.name} 触发技能选择！");
        owner.StartCoroutine(ChooseSkillCoroutine(availableChoices));
    }

    private IEnumerator ChooseSkillCoroutine(List<SkillData> availableChoices)
    {
        SkillData chosenSkill = null;

        yield return owner.battleManager.actionManager.RequestSkillChoice(
            availableChoices,
            (selectedData) => {
                chosenSkill = selectedData;
            }
        );

        if (chosenSkill != null)
        {
            owner.AddSkill(chosenSkill);
            Debug.Log($"【血脉】: {owner.name} 永久获得了 【{chosenSkill.skillName}】!");
            UpdateStatusUI();
        }
    }

    /// <summary>
    /// 获取【血脉】总选项中，玩家尚未拥有的技能列表
    /// </summary>
    private List<SkillData> GetAvailableChoices()
    {
        List<SkillData> choices = new List<SkillData>();
        if (skillData.skillChoices == null) return choices;

        foreach (SkillData option in skillData.skillChoices)
        {
            if (!owner.HasSkill(option))
            {
                choices.Add(option);
            }
        }
        return choices;
    }


    private void UpdateStatusUI()
    {
        if (owner.statusTextUI == null) return;

        int remainingChoices = GetAvailableChoices().Count;

        if (remainingChoices == 0)
        {
            owner.statusTextUI.text = "【血脉】(已觉醒)";
        }
        else
        {
            owner.statusTextUI.text = $"【血脉】(剩余 {remainingChoices} 次)";
        }
    }
}