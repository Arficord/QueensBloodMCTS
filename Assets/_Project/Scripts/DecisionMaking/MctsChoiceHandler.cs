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

    private float GetMoveSuccessProbability(GameCommand move, GameState gameState, CardPlayer player)
    {
        var gameStageClone = new GameState(gameState);

        return 0;
        //repeat 1000 times:
        //  clone game state
        //  apply move
        //  play until game concluded
        //
        //return win rate
    }
}
