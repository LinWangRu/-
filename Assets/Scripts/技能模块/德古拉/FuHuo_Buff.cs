using UnityEngine;
using static UnityEngine.GraphicsBuffer;

// 假设你有一个 BaseBuff 类 (如下面的辅助类所示)
public class FuHuo_Buff : BaseBuff
{
    private int attackIncrease;

    // 构造函数
    public FuHuo_Buff(PlayerCharacter target, int duration, int attackIncrease)
        : base(target, duration)
    {
        this.BuffName = "FuHuoBuff"; // 用于【嗜血】技能检查 
        this.attackIncrease = attackIncrease;
    }

    // Buff刚被添加时调用
    public override void OnApply()
    {
        // 自身物理攻击增加1点 
        target.physicalAttack += attackIncrease;
        Debug.Log($"【复活】Buff: {target.name} 物理攻击增加 {attackIncrease}!");
    }

    // Buff被移除时 (持续时间结束或被驱散)
    public override void OnRemove()
    {
        // 移除增益
        target.physicalAttack -= attackIncrease;
        Debug.Log($"【复活】Buff: {target.name} 物理攻击恢复正常。");
    }

    // (你可以根据需要重写 OnRoundEnd 来处理回合倒计时)
}