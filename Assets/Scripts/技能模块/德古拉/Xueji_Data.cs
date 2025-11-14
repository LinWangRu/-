using UnityEngine;

[CreateAssetMenu(fileName = "XueJi", menuName = "SkillData/DeGuLa/XueJi")]
public class XueJi_Data : SkillData
{
    [Range(0, 1)]
    public float reflectRatio = 0.5f;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new XueJi_Skill(owner, this);
    }
}