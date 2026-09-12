using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class MctsChoiceHandler : IChoiceHandler
{
    private const int ProbabilityCheckMoveItterations = 1000;
    private const int MaxLookupMoves = 100;

    private IChoiceHandler _internalChoiceHandler = new RandomChoiceHandler();

    public MctsChoiceHandler()
    {
        //ThreadPool.SetMinThreads(Environment.ProcessorCount, Environment.ProcessorCount);
    }

    public Task<GameCommand> SelectMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        return GetMostSuccessfulMove(moves, gameState, player);
    }

    private async Task<GameCommand> GetMostSuccessfulMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        GameCommand bestMove = null;
        var bestSuccessRate = float.NegativeInfinity;

        for (int i = 0; i < moves.Count; i++)
        {
            var move = moves[i];
            var successRate = await GetMoveSuccessProbability(move, gameState, player, ProbabilityCheckMoveItterations);

            if(successRate > bestSuccessRate)
            {
                bestMove = move;
                bestSuccessRate = successRate;
            }
        }
        Debug.Log($"{player.Title}: Best move is {moves.IndexOf(bestMove)} with {bestSuccessRate} rate");
        return bestMove;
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
                var moveClone = move.CloneForState(gameStageClone, cloneContainer);
                var playerClone = cloneContainer.GetCloneForOriginal(player);

                moveClone.Execute(_internalChoiceHandler);
                gameStageClone.EndTurn();
                var gameResult = PlayFullGame(gameStageClone, playerClone, _internalChoiceHandler);
                return gameResult;
            }, localSum =>
            {
                lock (lockObj)
                    gameResultSum += localSum;
            });

            return gameResultSum / iterations;
        });

        //Parallel
        //float gameResultSum = 0;

        //object lockObj = new object();
        //var options = new ParallelOptions { MaxDegreeOfParallelism = 3 };
        //var result = Parallel.For<float>(0, iterations, options, () => 0f, (i, state, localSum) =>
        //{
        //    var gameStageClone = new GameState(gameState, out var cloneContainer);
        //    var moveClone = move.CloneForState(gameStageClone, cloneContainer);
        //    var playerClone = cloneContainer.GetCloneForOriginal(player);

        //    moveClone.Execute(_internalChoiceHandler);
        //    gameStageClone.EndTurn();
        //    var gameResult = PlayFullGame(gameStageClone, playerClone, _internalChoiceHandler);
        //    return gameResult;
        //}, localSum =>
        //{
        //    lock (lockObj)
        //        gameResultSum += localSum;
        //});

        //var successRate = gameResultSum / iterations;
        //return Task.FromResult(successRate);

        //Non-parallel:
        //float gameResultSum = 0;

        //for (int i = 0; i < iterations; i++)
        //{
        //    var gameStageClone = new GameState(gameState, out var cloneContainer);
        //    var moveClone = move.CloneForState(gameStageClone, cloneContainer);
        //    var playerClone = cloneContainer.GetCloneForOriginal(player);

        //    moveClone.Execute(_internalChoiceHandler);
        //    gameStageClone.EndTurn();
        //    var gameResult = PlayFullGame(gameStageClone, playerClone, _internalChoiceHandler);
        //    gameResultSum += gameResult;
        //}

        //var successRate = gameResultSum / iterations;
        //return Task.FromResult(successRate);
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
