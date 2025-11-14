using UnityEngine;

[CreateAssetMenu(fileName = "CiSha", menuName = "SkillData/ASaXin/CiSha")]
public class CiSha_Data : SkillData
{
    [Header("【刺杀】")]
    public int healOnProc = 1;
    public int attackBuffOnProc = 1;
    public int buffDuration = 1; // Buff 持续1回合

    // (【隐匿】获胜时会增加印记)
    public int stacksToGainOnDodge = 1;

    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new CiSha_Skill(owner, this);
    }
}
