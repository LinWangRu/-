using UnityEngine;

[CreateAssetMenu(fileName = "TongXin", menuName = "SkillData/Pappit/TongXin")]
public class TongXin_Data : SkillData
{
    [Header("¡¾Í¬ÐÄ¡¿")]
    public int healMasterAmount = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new TongXin_Skill(owner, this);
    }
}