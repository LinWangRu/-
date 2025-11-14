using UnityEngine;

/// <summary>
/// 负责 RPS 阶段所有 AI 的出拳逻辑。
/// (已从 RPSGameManager.cs 中分离)
/// </summary>
public class RPS_AI_Manager : MonoBehaviour
{
    [Header("核心引用")]
    [SerializeField]
    [Tooltip("AI 需要 BattleManager 来检查队友存活状态")]
    private BattleManager battleManager;

    /// <summary>
    /// AI 决策的核心方法
    /// </summary>
    /// <param name="botIndex">AI 的索引 (1, 2, 或 3)</param>
    /// <param name="p0LastMove">P0 (真人) 上一轮的出拳 (用于P1)</param>
    /// <param name="p0CurrentMove">P0 (真人) 这一轮的出拳 (用于P3)</param>
    /// <returns>AI 决定出的拳</returns>
    public RPSGameManager.Move GetBotMove(int botIndex, RPSGameManager.Move p0LastMove, RPSGameManager.Move p0CurrentMove)
    {
        if (battleManager == null)
        {
            Debug.LogError("[RPS_AI_Manager] 缺少 BattleManager 引用！AI 将只会随机出拳。");
            return GetRandomMove();
        }

        switch (botIndex)
        {
            // P1 (Team B): 策略 - 队友存活时，50%反制P0，50%随机；队友阵亡后，100%随机
            case 1:
                // 检查队友 P2 (索引 2) 是否存活
                bool teammateAlive = (battleManager.players[2] != null && battleManager.players[2].currentHealth > 0);

                if (teammateAlive)
                {
                    // (*** P1 逻辑修改 1 ***)
                    // 队友存活时，不再 100% 反制，改为 50/50，避免被 P3 猜到
                    int chance = Random.Range(0, 2); // 0 或 1
                    if (chance == 0 && p0LastMove != RPSGameManager.Move.None)
                    {
                        return GetCounterMove(p0LastMove); // 50% 概率反制 P0 上一轮
                    }
                    else
                    {
                        return GetRandomMove(); // 50% 概率随机
                    }
                }
                else
                {
                    // (*** P1 逻辑修改 2 ***)
                    // 队友阵亡，P1 陷入绝望，完全随机出拳
                    Debug.Log("AI P1 (队友阵亡): 随机出拳！");
                    return GetRandomMove();
                }

            // P2 (Team B): 策略 - 纯随机
            case 2:
                // (逻辑不变)
                return GetRandomMove();

            // P3 (Team A): 策略 - 1/2 概率与 P0 组队, 1/2 概率 "捣乱"
            case 3:
                // 检查P0在这一轮的出拳
                if (p0CurrentMove != RPSGameManager.Move.None)
                {
                    // (*** P3 逻辑修改 ***)
                    // 概率从 2/3 (Random.Range(0, 3)) 调整为 1/2 (Random.Range(0, 2))
                    int chance = Random.Range(0, 2); // 随机生成 0 或 1

                    if (chance == 0) // 1/2 的概率 (0)
                    {
                        Debug.Log("AI P3: (1/2) 配合 P0");
                        return p0CurrentMove; // 复制P0的当前出拳 (合作)
                    }
                    else // 1/2 的概率 (1)
                    {
                        Debug.Log("AI P3: (1/2) 故意出不同！");
                        // 必须出一个与P0不同的拳 (捣乱)
                        return GetSabotageMove(p0CurrentMove);
                    }
                }
                else
                {
                    // 保险：如果P0出拳是None，则P3随机
                    return GetRandomMove();
                }

            default:
                return GetRandomMove();
        }
    }

    /// <summary>
    /// (从 RPSGameManager.cs 移入)
    /// </summary>
    private RPSGameManager.Move GetRandomMove()
    {
        return (RPSGameManager.Move)Random.Range(1, 4);
    }

    /// <summary>
    /// (从 RPSGameManager.cs 移入)
    /// </summary>
    private RPSGameManager.Move GetCounterMove(RPSGameManager.Move move)
    {
        switch (move)
        {
            case RPSGameManager.Move.Rock: return RPSGameManager.Move.Paper;
            case RPSGameManager.Move.Paper: return RPSGameManager.Move.Scissors;
            case RPSGameManager.Move.Scissors: return RPSGameManager.Move.Rock;
            default: return GetRandomMove();
        }
    }

    /// <summary>
    /// (从 RPSGameManager.cs 的 P3 逻辑中提取)
    /// </summary>
    private RPSGameManager.Move GetSabotageMove(RPSGameManager.Move p0Move)
    {
        // 确定另外两个选项是什么
        RPSGameManager.Move otherMove1;
        RPSGameManager.Move otherMove2;

        switch (p0Move)
        {
            case RPSGameManager.Move.Rock:
                otherMove1 = RPSGameManager.Move.Paper;
                otherMove2 = RPSGameManager.Move.Scissors;
                break;
            case RPSGameManager.Move.Paper:
                otherMove1 = RPSGameManager.Move.Rock;
                otherMove2 = RPSGameManager.Move.Scissors;
                break;
            case RPSGameManager.Move.Scissors:
                otherMove1 = RPSGameManager.Move.Rock;
                otherMove2 = RPSGameManager.Move.Paper;
                break;
            default:
                return GetRandomMove();
        }

        // 从那两个 "不同" 的出拳中随机选一个
        return (Random.Range(0, 2) == 0) ? otherMove1 : otherMove2;
    }
}
