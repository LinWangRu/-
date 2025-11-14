using UnityEngine;

public class CiSha_Buff : BaseBuff
{
    private int attackIncrease;

    public CiSha_Buff(PlayerCharacter target, int duration, int attackIncrease)
        : base(target, duration)
    {
        this.BuffName = "CiShaBuff";
        this.attackIncrease = attackIncrease;
    }

    public override void OnApply()
    {
        target.physicalAttack += attackIncrease;
        Debug.Log($"【刺杀】Buff: {target.name} 物理攻击增加 {attackIncrease}!");
    }

    public override void OnRemove()
    {
        target.physicalAttack -= attackIncrease;
        Debug.Log($"【刺杀】Buff: {target.name} 物理攻击恢复。");
    }
}
