using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class MctsChoiceHandler : IChoiceHandler
{
    private const int ProbabilityCheckMoveItterations = 1000;
    private const int MaxLookupMoves = 100;

    private IChoiceHandler _internalChoiceHandler = new RandomChoiceHandler();

    public Task<GameCommand> SelectMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        return Task.Run(() => GetMostSuccessfulMove(moves, gameState, player));
    }

    private GameCommand GetMostSuccessfulMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        GameCommand bestMove = null;
        var bestSuccessRate = float.NegativeInfinity;

        for (int i = 0; i < moves.Count; i++)
        {
            var move = moves[i];
            var successRate = GetMoveSuccessProbability(move, gameState, player, ProbabilityCheckMoveItterations);

            if(successRate > bestSuccessRate)
            {
                bestMove = move;
                bestSuccessRate = successRate;
            }
        }
        Debug.Log($"{player.Title}: Best move is {moves.IndexOf(bestMove)} with {bestSuccessRate} rate");
        return bestMove;
    }

    private float GetMoveSuccessProbability(GameCommand move, GameState gameState, CardPlayer player, int iterations)
    {
        long gameResultSumScaled = 0;

        Parallel.For(0, iterations, () => 0.0, (i, state, localSum) =>
        {
            var gameStageClone = new GameState(gameState, out var cloneContainer);
            var moveClone = move.CloneForState(gameStageClone, cloneContainer);
            var playerClone = cloneContainer.GetCloneForOriginal(player);

            var execTask = moveClone.Execute(_internalChoiceHandler);
            if (!execTask.IsCompleted) execTask.Wait();

            gameStageClone.EndTurn();
            var gameResult = PlayFullGame(gameStageClone, playerClone, _internalChoiceHandler);
            return localSum + gameResult;
        },
        localSum =>
        {
            System.Threading.Interlocked.Add(ref gameResultSumScaled, (long)(localSum * 1000));
        });

        var successRate = (float)((double)gameResultSumScaled / (iterations * 1000));
        return successRate;
    }

    private float PlayFullGame(GameState gameState, CardPlayer player, IChoiceHandler choiceHandler)
    {
        for (int i = 0; i < MaxLookupMoves; i++)
        {
            if(gameState.IsGameEnded)
            {
                //Debug.LogWarning($"Itteration Ended in {i} moves");
                if (!gameState.TryGetPlayerWithMostScore(out var winner, out _))
                {
                    return 0f; //DRAW
                }

                return winner == player ? 1 : -1;
            }

            var currentPlayer = gameState.TurnPlayer;
            var playableCards = currentPlayer.Hand.GetCardPlayMoves(gameState);

            if (playableCards.Count != 0)
            {
                var moveSelectionTask = choiceHandler.SelectMove(playableCards, gameState, currentPlayer);
                var moveToPlay = moveSelectionTask.IsCompleted ? moveSelectionTask.Result : moveSelectionTask.Result;
                var execTask = moveToPlay.Execute(choiceHandler);
                if (!execTask.IsCompleted) execTask.Wait();
            }
            else
            {
                var passMove = new GameCommand_Pass(currentPlayer);
                var execTask = passMove.Execute(choiceHandler);
                if (!execTask.IsCompleted) execTask.Wait();
            }

            gameState.EndTurn();
            //if(gameState.GameEnded)
            //{
            //    return player == gameState.winner 1 : 0;
            //}
        }

        Debug.LogError($"Cannot finish game in {MaxLookupMoves} moves");
        return 0;
    }
}
