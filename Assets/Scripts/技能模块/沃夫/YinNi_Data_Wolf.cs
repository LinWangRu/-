using UnityEngine;

[CreateAssetMenu(fileName = "YinNi_Wolf", menuName = "SkillData/WoFu/YinNi_Wolf")]
public class YinNi_Data_Wolf : SkillData
{
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new YinNi_Skill_Wolf(owner, this);
    }

    [Header("¡¾ÒþÄä¡¿")]
    public int damageReduction = 1;
}