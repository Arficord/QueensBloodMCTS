using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class MctsChoiceHandler : IChoiceHandler
{
    private const int MaxLookupMoves = 100;
    private int _probabilityCheckMoveItterations = 1000;

    private ImperfectionHelper _imperfectionHelper;
    private IChoiceHandler _internalChoiceHandler = new RandomChoiceHandler();

    public MctsChoiceHandler(ImperfectionHelper imperfectionHelper, int probabilityCheckMoveItterations = 1000)
    {
        _imperfectionHelper = imperfectionHelper;
        _probabilityCheckMoveItterations = probabilityCheckMoveItterations;
    }

    public Task<GameCommand> SelectMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        if(moves.Count == 1)
        {
            return Task.FromResult(moves[0]);
        }

        //return GetMostSuccessfulMoveWithBestMovePenalty(moves, gameState, player, 0.8);
        return GetMostSuccessfulMoveClamped(moves, gameState, player, -1f);
        //return GetMostSuccessfulMove(moves, gameState, player);
    }

    private async Task<GameCommand> GetMostSuccessfulMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        var count = moves.Count;

        GameCommand bestMove = null;
        var bestSuccessRate = float.NegativeInfinity;

        for (int i = 0; i < count; i++)
        {
            var move = moves[i];
            var successRate = await GetMoveSuccessProbability(move, gameState, player, _probabilityCheckMoveItterations);

            if (successRate >= 1f)
            {
                return move;
            }

            if (successRate > bestSuccessRate)
            {
                bestMove = move;
                bestSuccessRate = successRate;
            }
        }

        return bestMove;
    }

    private async Task<GameCommand> GetMostSuccessfulMoveClamped(List<GameCommand> moves, GameState gameState, CardPlayer player, float clampValue)
    {
        var count = moves.Count;

        GameCommand bestMove = null;
        var bestSuccessRate = float.NegativeInfinity;

        var startIndex = UnityEngine.Random.Range(0, count);
        for (int i = 0; i < count; i++)
        {
            var index = (startIndex + i) % count;
            var move = moves[index];
            var successRate = await GetMoveSuccessProbability(move, gameState, player, _probabilityCheckMoveItterations);

            if (successRate >= clampValue)
            {
                return move;
            }

            if (successRate > bestSuccessRate)
            {
                bestMove = move;
                bestSuccessRate = successRate;
            }
        }

        return bestMove;
    }


    private async Task<GameCommand> GetMostSuccessfulMoveWithBestMovePenalty(List<GameCommand> moves, GameState gameState, CardPlayer player, float penalty)
    {
        var count = moves.Count;
        if (count == 0) return null;
        if (count == 1) return moves[0];

        GameCommand bestMove = null;
        GameCommand secondMove = null;

        var bestRate = float.NegativeInfinity;
        var secondRate = float.NegativeInfinity;

        for (int i = 0; i < count; i++)
        {
            var move = moves[i];
            float rate = await GetMoveSuccessProbability(move, gameState, player, _probabilityCheckMoveItterations);

            if (rate > bestRate)
            {
                secondMove = bestMove;
                secondRate = bestRate;
                bestMove = move;
                bestRate = rate;
            }
            else if (rate > secondRate)
            {
                secondMove = move;
                secondRate = rate;

                if (secondRate >= 1f) return secondMove;
            }
        }

        return bestRate * penalty >= secondRate ? bestMove : secondMove;
    }

    private async Task<float> GetMoveSuccessProbability(GameCommand move, GameState gameState, CardPlayer player, int iterations)
    {
        return await Task.Run(() =>
        {
            float gameResultSum = 0;

            object lockObj = new object();
            var options = new ParallelOptions { MaxDegreeOfParallelism = 3 };
            var result = Parallel.For<float>(0, iterations, options, () => 0f, (i, state, localSum) =>
            {
                var gameStageClone = new GameState(gameState, out var cloneContainer);

                //If want to imperfection remove comment
                //ImperfectionGameState(_imperfectionHelper, gameStageClone, player);

                var moveClone = move.CloneForState(gameStageClone, cloneContainer);
                var playerClone = cloneContainer.GetCloneForOriginal(player);

                moveClone.Execute(_internalChoiceHandler);
                gameStageClone.EndTurn();
                var gameResult = PlayFullGame(gameStageClone, playerClone, _internalChoiceHandler);
                return localSum + gameResult;
            }, localSum =>
            {
                lock (lockObj)
                {
                    gameResultSum += localSum;
                }
            });

            return gameResultSum / iterations;
        });
    }

    private void ImperfectionGameState(ImperfectionHelper imperfectionHelperBase, GameState gameStageClone, CardPlayer player)
    {
        var imperfectionHelper = new ImperfectionHelper(imperfectionHelperBase);
        var probability = 1f - 0.5f;
        foreach (var gameStatePlayer in gameStageClone.Players)
        {
            if (player == gameStatePlayer)
            {
                imperfectionHelper.RandomizeDeckOrder(gameStatePlayer.Deck, probability);
                continue;
            }

            imperfectionHelper.ImperfectionatePlayer(gameStatePlayer, probability);
        }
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
            var playableCards = currentPlayer.Hand.GetUniqueCardPlayMoves(gameState);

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
