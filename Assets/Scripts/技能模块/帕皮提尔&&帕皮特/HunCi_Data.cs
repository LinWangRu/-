using UnityEngine;

[CreateAssetMenu(fileName = "HunCi", menuName = "SkillData/Pappit/HunCi")]
public class HunCi_Data : SkillData
{
    [Header("【魂刺】")]
    public float targetingTime = 5.0f; // 给予玩家选择目标的时间

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new HunCi_Skill(owner, this);
    }
}