using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // 引入UI命名空间，用于操作Text等
using TMPro; // 确保你已导入 TextMeshPro
using System.Linq; // 用于 List.Join 等操作

public class RPSGameManager : MonoBehaviour
{
    [Header("核心引用")]
    [SerializeField]
    private BattleManager battleManager;

    [SerializeField]
    [Tooltip("请拖拽场景中的 'RPS_AI_Manager' 物体")]
    private RPS_AI_Manager rpsAIManager;

    // (*** 注意：枚举需要 'public' 才能被 AI 管理器访问 ***)
    public enum Move { None, Rock, Paper, Scissors }
    public enum RoundResultType { Draw, SingleWin, TeamWin, TieBreaker }
    public struct RoundResult { public RoundResultType ResultType; public List<int> Winners; }

    [Header("UI 引用")]
    [SerializeField]
    private TextMeshProUGUI feedbackText;
    [SerializeField]
    private TextMeshProUGUI timerText;
    [SerializeField]
    private TextMeshProUGUI roundCounterText;
    [SerializeField]
    private Button rockButton;
    [SerializeField]
    private Button paperButton;
    [SerializeField]
    private Button scissorsButton;
    [SerializeField]
    private Image p1MoveImage;
    [SerializeField]
    private Image p2MoveImage;
    [SerializeField]
    private Image p3MoveImage;

    [Header("游戏设置")]
    [SerializeField]
    private float thinkTime = 3.0f;
    [SerializeField]
    private float drawDelay = 1.5f;
    [SerializeField]
    private float winDelay = 1.0f;

    [Header("团队设置")]
    [SerializeField]
    private int[] teamAPlayers = new int[] { 0, 3 }; // A队: P0 和 P3
    [SerializeField]
    private int[] teamBPlayers = new int[] { 1, 2 }; // B队: P1 和 P2

    private int currentRound = 1;
    private Move[] playerMoves = new Move[4];
    private bool isPlayerThinking = false;
    private Move lastPlayerMove = Move.None;


    void Start()
    {
        rockButton.onClick.AddListener(OnPlayerSelectRock);
        paperButton.onClick.AddListener(OnPlayerSelectPaper);
        scissorsButton.onClick.AddListener(OnPlayerSelectScissors);
        UpdateRoundUI();

        // (*** 新增安全检查 ***)
        if (rpsAIManager == null)
        {
            Debug.LogError("RPSGameManager 缺少 RPS_AI_Manager 引用！AI 将无法工作！", this.gameObject);
        }
    }

    // --- 核心游戏循环 (Coroutine) (*** 已重构 ***) ---
    public IEnumerator RunRPSRound()
    {
        // 1. 检查存活玩家
        List<int> livingPlayerIndices = new List<int>();
        foreach (PlayerCharacter pc in battleManager.players)
        {
            if (pc != null && pc.currentHealth > 0)
            {
                livingPlayerIndices.Add(pc.playerIndex);
            }
        }
        int livingCount = livingPlayerIndices.Count;

        if (livingCount <= 1)
        {
            Debug.Log("RPS 阶段跳过：存活玩家不足2人。");
            battleManager.StartActionPhase(-1); // -1 表示没有胜利者
            yield break;
        }

        RoundResult result = new RoundResult { ResultType = RoundResultType.Draw, Winners = null };
        int finalWinnerIndex = -1;
        List<int> tieBreakerPlayers = new List<int>();

        if (livingCount == 4)
        {
            // --- 规则 A: 4人满员 ---
            Debug.Log("RPS 阶段：4人生存，执行4人规则。");
            while (result.ResultType == RoundResultType.Draw)
            {
                ResetMoves();
                SetPlayerButtons(true);
                isPlayerThinking = true;
                feedbackText.text = "请出拳...";

                // 2. 玩家思考倒计时
                float timer = thinkTime;
                while (timer > 0 && isPlayerThinking)
                {
                    timer -= Time.deltaTime;
                    timerText.text = timer.ToString("F1");
                    yield return null;
                }
                isPlayerThinking = false;
                SetPlayerButtons(false);
                timerText.text = "0.0";

                // 4. 超时随机出拳
                if (playerMoves[0] == Move.None)
                {
                    playerMoves[0] = GetRandomMove_Internal(); // (使用本脚本的私有方法)

                    feedbackText.text = "超时！系统已为你随机出拳！";
                    yield return new WaitForSeconds(0.5f);
                }

                // 5. AI 出拳
                // (*** ↓↓↓ 核心修改：调用 AI 管理器 ↓↓↓ ***)
                playerMoves[1] = rpsAIManager.GetBotMove(1, lastPlayerMove, playerMoves[0]);
                playerMoves[2] = rpsAIManager.GetBotMove(2, lastPlayerMove, playerMoves[0]);
                playerMoves[3] = rpsAIManager.GetBotMove(3, lastPlayerMove, playerMoves[0]);

                lastPlayerMove = playerMoves[0]; // (更新P0的上轮出拳)

                SetMoveImage(p1MoveImage, playerMoves[1]);
                SetMoveImage(p2MoveImage, playerMoves[2]);
                SetMoveImage(p3MoveImage, playerMoves[3]);

                string movesDebug = $"A队 (P0: {playerMoves[0]}, P3: {playerMoves[3]}) | B队 (P1: {playerMoves[1]}, P2: {playerMoves[2]})";
                Debug.Log(movesDebug);
                feedbackText.text = movesDebug;
                yield return new WaitForSeconds(1.0f);

                // 7. 结算胜负 (使用4人规则)
                result = EvaluateRound(playerMoves);

                if (result.ResultType == RoundResultType.Draw)
                {
                    feedbackText.text = "平局！1.5秒后重新开始...";
                    yield return new WaitForSeconds(drawDelay);
                }
            } // 结束 4-player 'while (Draw)' loop

            // (9. (A) 决出胜负... 此处逻辑不变)
            switch (result.ResultType)
            {
                case RoundResultType.SingleWin:
                    finalWinnerIndex = result.Winners[0];
                    feedbackText.text = $"玩家 {finalWinnerIndex} (1v3) 获得行动权!";
                    break;
                case RoundResultType.TeamWin:
                    tieBreakerPlayers.AddRange(result.Winners);
                    bool isTeamA = (tieBreakerPlayers.Contains(teamAPlayers[0]));
                    feedbackText.text = isTeamA ? "A队 获胜! 队内猜拳决定..." : "B队 获胜! 队内猜拳决定...";
                    yield return new WaitForSeconds(1.5f);
                    break;
                case RoundResultType.TieBreaker:
                    tieBreakerPlayers.AddRange(result.Winners);
                    string playerList = string.Join(", ", tieBreakerPlayers.ConvertAll(p => $"P{p}"));
                    feedbackText.text = $"出现胜者: {playerList}! 开始猜拳决胜...";
                    yield return new WaitForSeconds(1.5f);
                    break;
            }
        }
        else // livingCount == 2 or 3
        {
            // --- 规则 B: 2或3人生存，直接进入 N-Way 决胜局 ---
            Debug.Log($"RPS 阶段：{livingCount}人生存，执行 N-Way 决胜局。");
            tieBreakerPlayers = new List<int>(livingPlayerIndices);
        }

        // 10. (新) 统一的 N-way 猜拳决胜循环
        while (finalWinnerIndex == -1 && tieBreakerPlayers.Count > 0)
        {
            if (tieBreakerPlayers.Count == 1)
            {
                finalWinnerIndex = tieBreakerPlayers[0];
                break;
            }

            feedbackText.text = $"决胜局: {string.Join(" vs ", tieBreakerPlayers.ConvertAll(p => $"P{p}"))}";
            Dictionary<int, Move> tieBreakMoves = new Dictionary<int, Move>();
            bool playerZeroInvolved = tieBreakerPlayers.Contains(0);

            if (playerZeroInvolved)
            {
                // P0 (真人) 参与决胜
                ResetMoves(); // 重置 playerMoves[0]
                SetPlayerButtons(true);
                isPlayerThinking = true;
                float tieTimer = thinkTime;
                while (tieTimer > 0 && isPlayerThinking)
                {
                    tieTimer -= Time.deltaTime;
                    timerText.text = tieTimer.ToString("F1");
                    yield return null;
                }
                isPlayerThinking = false;
                SetPlayerButtons(false);
                timerText.text = "0.0";

                Move p0Move = (playerMoves[0] == Move.None) ? GetRandomMove_Internal() : playerMoves[0];
                tieBreakMoves[0] = p0Move;
            }
            else
            {
                yield return new WaitForSeconds(1.0f);
            }

            // (*** ↓↓↓ 核心修改：调用 AI 管理器 (决胜局) ↓↓↓ ***)
            // (获取 P0 在本轮决胜局的出拳，如果P0参与了的话)
            Move p0TiebreakerMove = tieBreakMoves.ContainsKey(0) ? tieBreakMoves[0] : Move.None;

            foreach (int playerIndex in tieBreakerPlayers)
            {
                if (playerIndex != 0) // P0 的出拳(如果参与)已经获取了
                {
                    // (使用 P0 的 *上轮* 拳法 + P0 的 *本轮决胜局* 拳法)
                    tieBreakMoves[playerIndex] = rpsAIManager.GetBotMove(
                        playerIndex,
                        lastPlayerMove,
                        p0TiebreakerMove
                    );
                }
            }

            // (如果 P0 参与了决胜局，更新 lastPlayerMove)
            if (playerZeroInvolved)
            {
                lastPlayerMove = tieBreakMoves[0];
            }
            // (*** ↑↑↑ 修改结束 ↑↑↑ ***)


            // C. (显示)
            string movesFeedback = "";
            foreach (var pair in tieBreakMoves)
            {
                movesFeedback += $"P{pair.Key}: {pair.Value} | ";
            }
            feedbackText.text = movesFeedback;
            yield return new WaitForSeconds(1.5f);

            // D. (结算)
            List<int> nextRoundWinners = EvaluateTieBreaker(tieBreakMoves);

            if (nextRoundWinners.Count == 1)
            {
                finalWinnerIndex = nextRoundWinners[0];
                feedbackText.text = $"玩家 {finalWinnerIndex} 获得最终行动权!";
            }
            else if (nextRoundWinners.Count == 0 || nextRoundWinners.Count == tieBreakerPlayers.Count)
            {
                feedbackText.text = "决胜局平局! 3秒后重新... ";
                yield return new WaitForSeconds(drawDelay);
            }
            else
            {
                feedbackText.text = "决出下轮... 3秒后继续...";
                tieBreakerPlayers = new List<int>(nextRoundWinners); // 更新列表
                yield return new WaitForSeconds(drawDelay);
            }
        } // 结束 N-Way loop

        // 11. (行动阶段)
        Debug.Log($"行动权交予: 玩家 {finalWinnerIndex}");
        battleManager.StartActionPhase(finalWinnerIndex);
    }

    // --- 核心结算逻辑 (--- 逻辑不变 ---) ---
    private RoundResult EvaluateRound(Move[] moves)
    {
        // (*** 此方法的全部内容 保持不变 ***)
        Dictionary<Move, List<int>> moveCounts = new Dictionary<Move, List<int>>();
        moveCounts[Move.Rock] = new List<int>();
        moveCounts[Move.Paper] = new List<int>();
        moveCounts[Move.Scissors] = new List<int>();
        for (int i = 0; i < 4; i++) { if (moves[i] != Move.None) { moveCounts[moves[i]].Add(i); } }
        if (moveCounts[Move.Rock].Count == 1 && moveCounts[Move.Scissors].Count == 3)
            return new RoundResult { ResultType = RoundResultType.SingleWin, Winners = moveCounts[Move.Rock] };
        if (moveCounts[Move.Paper].Count == 1 && moveCounts[Move.Rock].Count == 3)
            return new RoundResult { ResultType = RoundResultType.SingleWin, Winners = moveCounts[Move.Paper] };
        if (moveCounts[Move.Scissors].Count == 1 && moveCounts[Move.Paper].Count == 3)
            return new RoundResult { ResultType = RoundResultType.SingleWin, Winners = moveCounts[Move.Scissors] };
        if (moveCounts[Move.Scissors].Count == 3 && moveCounts[Move.Paper].Count == 1)
            return new RoundResult { ResultType = RoundResultType.TieBreaker, Winners = moveCounts[Move.Scissors] };
        if (moveCounts[Move.Rock].Count == 3 && moveCounts[Move.Scissors].Count == 1)
            return new RoundResult { ResultType = RoundResultType.TieBreaker, Winners = moveCounts[Move.Rock] };
        if (moveCounts[Move.Paper].Count == 3 && moveCounts[Move.Rock].Count == 1)
            return new RoundResult { ResultType = RoundResultType.TieBreaker, Winners = moveCounts[Move.Paper] };
        Move teamAMove1 = moves[teamAPlayers[0]]; Move teamAMove2 = moves[teamAPlayers[1]];
        Move teamBMove1 = moves[teamBPlayers[0]]; Move teamBMove2 = moves[teamBPlayers[1]];
        bool teamA_SameMove = (teamAMove1 == teamAMove2 && teamAMove1 != Move.None);
        bool teamB_SameMove = (teamBMove1 == teamBMove2 && teamBMove1 != Move.None);
        if (teamA_SameMove && teamB_SameMove)
        {
            if (DoesABeatB(teamAMove1, teamBMove1))
                return new RoundResult { ResultType = RoundResultType.TeamWin, Winners = new List<int>(teamAPlayers) };
            else if (DoesABeatB(teamBMove1, teamAMove1))
                return new RoundResult { ResultType = RoundResultType.TeamWin, Winners = new List<int>(teamBPlayers) };
        }
        if (moveCounts[Move.Paper].Count == 2 && moveCounts[Move.Rock].Count == 2)
            return new RoundResult { ResultType = RoundResultType.TieBreaker, Winners = moveCounts[Move.Paper] };
        if (moveCounts[Move.Scissors].Count == 2 && moveCounts[Move.Paper].Count == 2)
            return new RoundResult { ResultType = RoundResultType.TieBreaker, Winners = moveCounts[Move.Scissors] };
        if (moveCounts[Move.Rock].Count == 2 && moveCounts[Move.Scissors].Count == 2)
            return new RoundResult { ResultType = RoundResultType.TieBreaker, Winners = moveCounts[Move.Rock] };
        return new RoundResult { ResultType = RoundResultType.Draw, Winners = null };
    }


    private bool DoesABeatB(Move a, Move b)
    {
        // (*** 此方法的全部内容 保持不变 ***)
        if (a == Move.Rock && b == Move.Scissors) return true;
        if (a == Move.Paper && b == Move.Rock) return true;
        if (a == Move.Scissors && b == Move.Paper) return true;
        return false;
    }

    private List<int> EvaluateTieBreaker(Dictionary<int, Move> moves)
    {
        // (*** 此方法的全部内容 保持不变 ***)
        List<int> winners = new List<int>();
        if (moves.Count <= 1) { return new List<int>(moves.Keys); }
        bool hasRock = moves.ContainsValue(Move.Rock);
        bool hasPaper = moves.ContainsValue(Move.Paper);
        bool hasScissors = moves.ContainsValue(Move.Scissors);
        if (hasRock && hasPaper && hasScissors) { return winners; }
        if ((hasRock && !hasPaper && !hasScissors) ||
            (!hasRock && hasPaper && !hasScissors) ||
            (!hasRock && !hasPaper && !hasScissors)) { return winners; }
        Move winningMove = Move.None;
        if (hasRock && hasScissors && !hasPaper) winningMove = Move.Rock;
        else if (hasPaper && hasRock && !hasScissors) winningMove = Move.Paper;
        else if (hasScissors && hasPaper && !hasRock) winningMove = Move.Scissors;
        if (winningMove != Move.None)
        {
            foreach (var pair in moves)
            {
                if (pair.Value == winningMove) { winners.Add(pair.Key); }
            }
        }
        return winners;
    }


    // (*** ↓↓↓ AI 逻辑部分 (重构) ↓↓↓ ***)

    // (*** GetBotMove() 已被删除 ***)
    // (*** GetCounterMove() 已被删除 ***)
    // (*** GetRandomMove() 已被删除 ***)

    /// <summary>
    /// (重新添加) 此脚本内部需要一个随机函数，用于 P0 超时
    /// </summary>
    private Move GetRandomMove_Internal()
    {
        return (Move)Random.Range(1, 4);
    }

    // --- 按钮点击函数 (保持不变) ---
    public void OnPlayerSelectRock()
    {
        if (isPlayerThinking)
        {
            playerMoves[0] = Move.Rock;
            isPlayerThinking = false;
            SetPlayerButtons(false);
        }
    }
    public void OnPlayerSelectPaper()
    {
        if (isPlayerThinking)
        {
            playerMoves[0] = Move.Paper;
            isPlayerThinking = false;
            SetPlayerButtons(false);
        }
    }
    public void OnPlayerSelectScissors()
    {
        if (isPlayerThinking)
        {
            playerMoves[0] = Move.Scissors;
            isPlayerThinking = false;
            SetPlayerButtons(false);
        }
    }

    // --- 辅助函数 (保持不变) ---
    private Dictionary<Move, string> moveToChineseName = new Dictionary<Move, string>()
    {
        { Move.Rock, "石头" },
        { Move.Paper, "布" },
        { Move.Scissors, "剪刀" }
    };
    private void SetMoveImage(Image targetImage, Move move)
    {
        if (targetImage == null) return;
        if (move == Move.None) { targetImage.enabled = false; return; }
        if (moveToChineseName.TryGetValue(move, out string chineseName))
        {
            Sprite moveSprite = Resources.Load<Sprite>($"Image/Button/{chineseName}");
            if (moveSprite != null)
            {
                targetImage.sprite = moveSprite;
                targetImage.enabled = true;
            }
            else { targetImage.enabled = false; Debug.LogWarning($"未找到中文名称为「{chineseName}」的图片资源"); }
        }
        else { targetImage.enabled = false; Debug.LogWarning($"未配置{move}对应的中文图片名称"); }
    }
    private void ResetMoves()
    {
        for (int i = 0; i < playerMoves.Length; i++) { playerMoves[i] = Move.None; }
        if (p1MoveImage != null) p1MoveImage.enabled = false;
        if (p2MoveImage != null) p2MoveImage.enabled = false;
        if (p3MoveImage != null) p3MoveImage.enabled = false;
    }
    private void SetPlayerButtons(bool state)
    {
        if (rockButton) rockButton.interactable = state;
        if (paperButton) paperButton.interactable = state;
        if (scissorsButton) scissorsButton.interactable = state;
    }
    private void UpdateRoundUI()
    {
        if (roundCounterText) { roundCounterText.text = $"Round: {currentRound}"; }
    }
    public void PrepareForNewRound()
    {
        currentRound++;
        UpdateRoundUI();
    }
    public int GetCurrentRound()
    {
        return currentRound;
    }
}