using UnityEngine;

[CreateAssetMenu(fileName = "FengBao", menuName = "SkillData/GuLan/FengBao")]
public class FengBao_Data : SkillData
{
    [Header("¡¾·ç±©¡¿")]
    public int initialStacks = 2;
    public int gainStackOnKill = 1;
    public int counterDamage = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new FengBao_Skill(owner, this);
    }
}