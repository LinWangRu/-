using UnityEngine;

/// <summary>
/// 【月神】的 SkillData
/// </summary>
[CreateAssetMenu(fileName = "YueShen", menuName = "GameData/Skills/YueShen")]
public class YueShen_Data : SkillData
{
    // 【月神】没有可配置的参数
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new YueShen_Skill(owner, this);
    }
}