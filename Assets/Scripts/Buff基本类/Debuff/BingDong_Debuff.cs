using UnityEngine;

/// <summary>
/// 【冰冻】Debuff (现在继承自 BaseDebuff)
/// </summary>
public class BingDong_Debuff : BaseDebuff // (继承自 BaseDebuff)
{
    public BingDong_Debuff(PlayerCharacter target, int duration) : base(target, duration)
    {
        this.BuffName = "冰冻";
        this.Duration = duration; // (来自 优姬奥娜.txt: "持续1轮")
    }

    public override void OnApply()
    {
        Debug.Log($"[BingDong_Debuff] {target.name} 被【冰冻】了！");
        if (target.statusTextUI != null)
        {
            target.statusTextUI.text += "[冰冻]";
        }
    }

    public override void OnRemove()
    {
        Debug.Log($"[BingDong_Debuff] {target.name} 的【冰冻】效果解除了！");
        if (target.statusTextUI != null)
        {
            target.statusTextUI.text = target.statusTextUI.text.Replace("[冰冻]", "");
        }
    }
}