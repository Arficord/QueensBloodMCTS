using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Multiplayer.PlayMode;
using UnityEngine;

public class MctsChoiceHandler : IChoiceHandler
{
    private IChoiceHandler _internalChoiceHandler = new RandomChoiceHandler();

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
            var successRate = GetMoveSuccessProbability(move, gameState, player, 99999);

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
            var gameStageClone = new GameState(gameState, out var cloneContainer);
            var moveClone = move.CloneForState(gameState, cloneContainer);
            moveClone.Execute(_internalChoiceHandler);
            gameStageClone.EndTurn();
            var gameResult = PlayFullGame(gameState, player, _internalChoiceHandler);
            gameResultSum += gameResult;
            games++;
            Debug.Log($"Mind Game [{games}] ended result: {gameResult}");
        }

        var successRate = gameResultSum / games;
        return successRate;
    }

    private float PlayFullGame(GameState gameState, CardPlayer player, IChoiceHandler choiceHandler)
    {
        for (int i = 0; i < 99999; i++)
        {
            //while(currentPlayerHasMovesLeft)
            {
                //var moves = gameState.GetCurrentPlayerMoves
                //moves[random].Execute(gameState, player)
            }
            if(gameState.IsGameEnded)
            {
                if(!gameState.TryGetPlayerWithMostScore(out var winner, out _))
                {
                    return 0.5f; //DRAW
                }

                return winner == player ? 1 : 0;
            }

            var currentPlayer = gameState.TurnPlayer;
            var playableCards = currentPlayer.Hand.GetCardPlayMoves(gameState);

            if (playableCards.Count != 0)
            {
                var moveSelectionTask = choiceHandler.SelectMove(playableCards, gameState, currentPlayer);
                var moveToPlay = moveSelectionTask.Result;
                moveToPlay.Execute(choiceHandler);
            }
            else
            {
                var passMove = new GameCommand_Pass(currentPlayer);
                passMove.Execute(choiceHandler);
            }

            gameState.EndTurn();
            //if(gameState.GameEnded)
            //{
            //    return player == gameState.winner 1 : 0;
            //}
        }

        Debug.LogError($"Cannot finish game in {99999} moves");
        return 0;
    }
}
