using UnityEngine;

/// <summary>
/// 【雪音】的 SkillData
/// </summary>
[CreateAssetMenu(fileName = "XueYin", menuName = "SkillData/YouJiAoNa/XueYin")]
public class XueYin_Data : SkillData
{
    [Header("【冰甲】参数")]
    [Tooltip("冰盾减伤百分比 (例如: 50 表示 50%)")]
    public float damageReductionPercent = 50f;

    [Tooltip("每有角色进入冰冻时回复的体力")]
    [Min(0)]
    public int healOnFreeze = 1;

    /// <summary>
    /// 覆盖基类方法，创建技能的运行时实例
    /// </summary>
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        // 将自身 (this) 作为 data 传入技能逻辑类
        return new XueYin_Skill(owner, this);
    }
}