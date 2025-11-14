using UnityEngine;

[CreateAssetMenu(fileName = "MiYao", menuName = "SkillData/DuoErTe/MiYao")]
public class MiYao_Data : SkillData
{
    [Header("【秘药】")]
    [Tooltip("需要累积多少层才能触发")]
    public int stacksToTrigger = 2;
    [Tooltip("触发时回复的体力值")]
    public int healAmount = 2;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new MiYao_Skill(owner, this);
    }
}