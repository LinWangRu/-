using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "XueMai", menuName = "SkillData/WoFu/XueMai")]
public class XueMai_Data : SkillData
{
    public override BaseSkill CreateSkill(PlayerCharacter owner)
    {
        return new XueMai_Skill(owner, this);
    }

    [Header("【血脉】选项")]
    [Tooltip("将 嗜血_Data, 隐匿_Data (沃夫), 暴戾_Data 拖到这里")]
    public List<SkillData> skillChoices;
}
