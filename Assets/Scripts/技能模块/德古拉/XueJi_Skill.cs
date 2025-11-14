using UnityEngine;

public class XueJi_Skill : BaseSkill
{
    private XueJi_Data skillData;

    public XueJi_Skill(PlayerCharacter owner, SkillData data) : base(owner, data)
    {
        this.skillData = (XueJi_Data)data;
    }

    public override void OnAfterTakeDamage(PlayerCharacter attacker, int finalDamage, DamageType type)
    {
        if (type == DamageType.True)
        {
            return; 
        }
        if (type == DamageType.Magical)
        {
            return;
        }

        if (attacker != null && attacker != owner && finalDamage > 0)
        {
            int reflectDamage = Mathf.FloorToInt(finalDamage * skillData.reflectRatio);
            if (reflectDamage > 0)
            {
                Debug.Log($"【血祭】触发! (受到 {type.ToString()} 伤害) 对 {attacker.name} 造成 {reflectDamage} 点真实伤害");

                owner.battleManager.ProcessCounterDamage(owner, attacker, reflectDamage);
            }
        }
    }
}