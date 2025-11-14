using UnityEngine;

/// <summary>
/// 【魔枪】技能的数据 (但丁)
/// </summary>
[CreateAssetMenu(fileName = "MoQiang", menuName = "SkillData/Dante/MoQiang")]
public class MoQiang_Data : SkillData
{
    [Header("【魔枪】效果")]
    [Tooltip("额外造成的法术伤害")]
    public int extraDamage = 1;

    /// <summary>
    /// 实现 SkillData 的抽象方法
    /// </summary>
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        // 返回这个数据对应的 技能逻辑 实例
        return new MoQiang_Skill(owner, this);
    }
}