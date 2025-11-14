using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

// (枚举保持不变)
public enum DuelResult
{
    Win,
    Lose,
    Tie
}

/// <summary>
/// 1v1 猜拳决斗管理器
/// (已修正: 增加了 timerText 引用来显示倒计时)
/// </summary>
public class RPSDuelManager : MonoBehaviour
{
    [Header("UI 引用 (与 RPSGameManager 相同)")]
    [SerializeField]
    private TextMeshProUGUI feedbackText;

    // (*** 核心修改 1: 添加 timerText 引用 ***)
    [SerializeField]
    [Tooltip("请拖拽 Canvas -> RPS UI -> TimerText (TMP)")]
    private TextMeshProUGUI timerText; // (新增)

    [SerializeField]
    private Button rockButton;
    [SerializeField]
    private Button paperButton;
    [SerializeField]
    private Button scissorsButton;

    [Header("游戏设置")]
    [SerializeField]
    private float thinkTime = 3.0f; // 玩家思考时间

    private RPSGameManager.Move playerMove;
    private bool isWaitingForPlayer;

    void Awake()
    {
        // (绑定逻辑保持不变)
        rockButton.onClick.AddListener(() => OnPlayerSelect(RPSGameManager.Move.Rock));
        paperButton.onClick.AddListener(() => OnPlayerSelect(RPSGameManager.Move.Paper));
        scissorsButton.onClick.AddListener(() => OnPlayerSelect(RPSGameManager.Move.Scissors));
        SetPlayerButtons(false);
    }

    void OnEnable()
    {
        // (新增) 确保每次激活时，timerText 是干净的
        if (timerText != null)
        {
            timerText.text = "";
        }
    }

    /// <summary>
    /// (由 YinNi_Skill 调用)
    /// 运行一个 1v1 决斗，不计平局
    /// (*** 已修改: 使用 GetPlayerMoveWithTimer ***)
    /// </summary>
    public IEnumerator RunDuel(PlayerCharacter duelistA, PlayerCharacter duelistB, System.Action<bool> onA_Wins_Callback)
    {
        bool a_wins = false;
        bool duelOver = false;

        while (!duelOver)
        {
            RPSGameManager.Move moveA = RPSGameManager.Move.None;
            RPSGameManager.Move moveB = RPSGameManager.Move.None;

            // 1. 获取 A 的出拳
            if (duelistA.playerIndex == 0)
            {
                // A 是真人玩家
                yield return GetPlayerMoveWithTimer(
                    $"【隐匿】决斗 ({duelistA.name}): 请出拳...",
                    (selectedMove) => { moveA = selectedMove; }
                );
            }
            else
            {
                // A 是 AI
                feedbackText.text = "【隐匿】决斗: AI 思考中...";
                yield return new WaitForSeconds(0.5f);
                moveA = GetRandomMove();
            }

            // 2. 获取 B 的出拳
            if (duelistB.playerIndex == 0)
            {
                // B 是真人玩家
                yield return GetPlayerMoveWithTimer(
                    $"【隐匿】决斗 ({duelistB.name}): 请出拳...",
                    (selectedMove) => { moveB = selectedMove; }
                );
            }
            else
            {
                // B 是 AI
                moveB = GetRandomMove();
            }

            // 3. 结算 (逻辑不变)
            feedbackText.text = $"{duelistA.name}: {moveA} vs {duelistB.name}: {moveB}";
            yield return new WaitForSeconds(1.5f);

            if (moveA == moveB)
            {
                feedbackText.text = "平局! 重新猜拳...";
                yield return new WaitForSeconds(1.0f);
            }
            else if (DoesABeatB(moveA, moveB))
            {
                a_wins = true;
                duelOver = true;
                feedbackText.text = $"{duelistA.name} 获胜!";
            }
            else
            {
                a_wins = false;
                duelOver = true;
                feedbackText.text = $"{duelistB.name} 获胜!";
            }
        }

        yield return new WaitForSeconds(1.0f);
        feedbackText.text = ""; // 清空 feedback
        if (timerText != null) timerText.text = ""; // 清空 timer

        onA_Wins_Callback(a_wins);
    }

    /// <summary>
    /// (用于【决斗】)
    /// 运行一个 *单次* 1v1 决斗，会计平局
    /// (*** 已修改: 使用 GetPlayerMoveWithTimer ***)
    /// </summary>
    public IEnumerator RunSingleDuel(PlayerCharacter duelistA, PlayerCharacter duelistB, System.Action<DuelResult> onResultCallback)
    {
        RPSGameManager.Move moveA = RPSGameManager.Move.None;
        RPSGameManager.Move moveB = RPSGameManager.Move.None;

        // 1. 获取 A 的出拳
        if (duelistA.playerIndex == 0)
        {
            yield return GetPlayerMoveWithTimer(
                $"【决斗】 ({duelistA.name}): 请出拳...",
                (selectedMove) => { moveA = selectedMove; }
            );
        }
        else
        {
            feedbackText.text = "【决斗】: AI 思考中...";
            yield return new WaitForSeconds(0.5f);
            moveA = GetRandomMove();
        }

        // 2. 获取 B 的出拳
        if (duelistB.playerIndex == 0)
        {
            yield return GetPlayerMoveWithTimer(
                $"【决斗】 ({duelistB.name}): 请出拳...",
                (selectedMove) => { moveB = selectedMove; }
            );
        }
        else
        {
            moveB = GetRandomMove();
        }

        // 3. 结算 (逻辑不变)
        feedbackText.text = $"{duelistA.name}: {moveA} vs {duelistB.name}: {moveB}";
        yield return new WaitForSeconds(1.5f);

        DuelResult finalResult;
        if (moveA == moveB)
        {
            finalResult = DuelResult.Tie;
            feedbackText.text = "决斗: 平局!";
        }
        else if (DoesABeatB(moveA, moveB))
        {
            finalResult = DuelResult.Win;
            feedbackText.text = $"决斗: {duelistA.name} 获胜!";
        }
        else
        {
            finalResult = DuelResult.Lose;
            feedbackText.text = $"决斗: {duelistB.name} 获胜!";
        }

        yield return new WaitForSeconds(1.0f);
        feedbackText.text = ""; // 清空 feedback
        if (timerText != null) timerText.text = ""; // 清空 timer

        onResultCallback(finalResult);
    }


    // --- (*** 核心修改 2: 更新辅助协程 ***) ---
    /// <summary>
    /// (新增) 封装了玩家的计时器输入逻辑
    /// </summary>
    private IEnumerator GetPlayerMoveWithTimer(string prompt, System.Action<RPSGameManager.Move> onMoveSelected)
    {
        // 1. 准备阶段
        feedbackText.text = prompt; // (*** 修改: 只显示提示 ***)

        // (*** 修改: 将计时器设置到 timerText ***)
        if (timerText != null)
        {
            timerText.text = thinkTime.ToString("F1");
        }

        SetPlayerButtons(true);
        isWaitingForPlayer = true;
        playerMove = RPSGameManager.Move.None;

        // 2. 倒计时循环
        float timer = thinkTime;
        while (timer > 0 && isWaitingForPlayer)
        {
            // (*** 修改: 更新 timerText ***)
            if (timerText != null)
            {
                timerText.text = timer.ToString("F1");
            }
            timer -= Time.deltaTime;
            yield return null;
        }

        // 3. 锁定阶段
        SetPlayerButtons(false);
        if (timerText != null)
        {
            timerText.text = "0.0";
        }

        // 4. 检查是否超时
        if (playerMove == RPSGameManager.Move.None)
        {
            feedbackText.text = "超时！系统已为你随机出拳！";
            yield return new WaitForSeconds(0.5f);
            playerMove = GetRandomMove();
        }

        // 5. 返回结果
        onMoveSelected(playerMove);

        // 6. 清理
        // (feedbackText 会在父协程中被清理)
        if (timerText != null)
        {
            timerText.text = ""; // 清理 timerText
        }
    }


    // --- 辅助方法 (保持不变) ---
    private void OnPlayerSelect(RPSGameManager.Move move)
    {
        if (isWaitingForPlayer)
        {
            playerMove = move;
            isWaitingForPlayer = false;
        }
    }

    private void SetPlayerButtons(bool state)
    {
        rockButton.interactable = state;
        paperButton.interactable = state;
        scissorsButton.interactable = state;
    }

    private RPSGameManager.Move GetRandomMove()
    {
        return (RPSGameManager.Move)Random.Range(1, 4);
    }

    private bool DoesABeatB(RPSGameManager.Move a, RPSGameManager.Move b)
    {
        if (a == RPSGameManager.Move.Rock && b == RPSGameManager.Move.Scissors) return true;
        if (a == RPSGameManager.Move.Paper && b == RPSGameManager.Move.Rock) return true;
        if (a == RPSGameManager.Move.Scissors && b == RPSGameManager.Move.Paper) return true;
        return false;
    }
}