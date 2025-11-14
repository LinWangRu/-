using UnityEngine;

/// <summary>
/// 【决斗】技能的数据
/// </summary>
[CreateAssetMenu(fileName = "JueDou", menuName = "SkillData/BaSaKa/JueDou")]
public class JueDou_Data : SkillData
{

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        // 返回这个数据对应的 技能逻辑 实例
        return new JueDou_Skill(owner, this);
    }
}