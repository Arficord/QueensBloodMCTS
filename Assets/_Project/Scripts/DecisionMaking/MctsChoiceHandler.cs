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

        return GetMostSuccessfulMove(moves, gameState, player);
    }

    private async Task<GameCommand> GetMostSuccessfulMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        GameCommand bestMove = null;
        var bestSuccessRate = float.NegativeInfinity;

        for (int i = 0; i < moves.Count; i++)
        {
            var move = moves[i];
            var successRate = await GetMoveSuccessProbability(move, gameState, player, _probabilityCheckMoveItterations);

            Debug.Log($"- {player.Title}: Looking at move {i}/{moves.Count} with {successRate} rate. {move.GetDebugText()}");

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

        Debug.Log($"{player.Title}: Best move is {moves.IndexOf(bestMove)} with {bestSuccessRate} rate. {bestMove.GetDebugText()}");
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
                //If want to imperfection remove comment
                ImperfectionGameState(gameStageClone, player);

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

    private void ImperfectionGameState(GameState gameStageClone, CardPlayer player)
    {
        foreach (var gameStatePlayer in gameStageClone.Players)
        {
            if (player == gameStatePlayer)
            {
                gameStatePlayer.Deck.Shuffle();
                continue;
            }

            _imperfectionHelper.ImperfectionatePlayer(gameStatePlayer);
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
