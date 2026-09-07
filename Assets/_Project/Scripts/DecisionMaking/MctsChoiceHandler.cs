using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class MctsChoiceHandler : IChoiceHandler
{
    public Task<GameCommand> SelectMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        var executeMove = GetMostSuccessfulMove(moves, gameState, player);
        return Task.FromResult(executeMove);
    }

    private GameCommand GetMostSuccessfulMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        GameCommand bestMove = null;
        var bestSuccessRate = float.NegativeInfinity;

        for (int i = 0; i < moves.Count; i++)
        {
            var move = moves[i];
            var successRate = GetMoveSuccessProbability(move, gameState, player);

            if(successRate > bestSuccessRate)
            {
                bestMove = move;
                bestSuccessRate = successRate;
            }
        }

        return bestMove;
    }

    private float GetMoveSuccessProbability(GameCommand move, GameState gameState, CardPlayer player, int iterations)
    {
        float games = 0;
        float gameResultSum = 0;

        for (int i = 0; i < iterations; i++)
        {
            var gameStageClone = new GameState(gameState);
            //TODO: apply move
            var gameResult = PlayFullGame(gameState, player);
            gameResultSum += gameResult;
            games++;
        }

        var successRate = gameResultSum / games;
        return successRate;
    }

    private float PlayFullGame(GameState gameState, CardPlayer player)
    {
        for (int i = 0; i < 99999; i++)
        {
            //while(currentPlayerHasMovesLeft)
            {
                //var moves = gameState.GetCurrentPlayerMoves
                //moves[random].Execute(gameState, player)
            }
            gameState.EndTurn();
            //if(gameState.GameEnded)
            //{
            //    return player == gameState.winner 1 : 0;
            //}
        }

        Debug.LogError("Cannot finish game in 99999 moves");
        return 0;
    }
}
