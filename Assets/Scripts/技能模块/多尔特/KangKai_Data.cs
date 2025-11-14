using UnityEngine;

[CreateAssetMenu(fileName = "KangKai", menuName = "SkillData/DuoErTe/KangKai")]
public class KangKai_Data : SkillData
{
    [Header("【慷慨】")]
    [Tooltip("发动技能时，自己回复的体力")]
    public int selfHealAmount = 1;
    [Tooltip("发动技能时，队友回复的体力")]
    public int teamHealAmount = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new KangKai_Skill(owner, this);
    }
}