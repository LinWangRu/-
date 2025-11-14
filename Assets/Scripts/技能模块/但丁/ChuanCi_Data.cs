using UnityEngine;

/// <summary>
/// 【穿刺】技能的数据 (但丁)
/// </summary>
[CreateAssetMenu(fileName = "ChuanCi", menuName = "SkillData/Dante/ChuanCi")]
public class ChuanCi_Data : SkillData
{
    /// <summary>
    /// 实现 SkillData 的抽象方法
    /// </summary>
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        // 返回这个数据对应的 技能逻辑 实例
        return new ChuanCi_Skill(owner, this);
    }
}