using UnityEngine;

[CreateAssetMenu(fileName = "JiuJi", menuName = "SkillData/DuoErTe/JiuJi")]
public class JiuJi_Data : SkillData
{
    [Header("【救济】")]
    [Tooltip("发动技能时，自己消耗的体力")]
    public int healthCost = 1;
    [Tooltip("发动技能时，队友回复的体力")]
    public int teamHealAmount = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new JiuJi_Skill(owner, this);
    }
}
