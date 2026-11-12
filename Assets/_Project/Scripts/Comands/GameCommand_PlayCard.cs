using System.Threading.Tasks;
using UnityEngine;

public class GameCommand_PlayCard : GameCommand
{
    private Card _card;
    private GameState _gameState;

    public GameCommand_PlayCard(Card card, GameState gameState)
    {
        _card = card;
        _gameState = gameState;
    }

    public override Task Execute(IChoiceHandler choiceHandler)
    {
        var owner = _card.Owner;
        var hand = owner.Hand;

        var moves = _card.GetAwailablePlayMoves(_card, _gameState);

        if (moves == null || moves.Count == 0)
        {
            Debug.LogWarning("No valid moves");
            return Task.CompletedTask;
        }

        var moveTask = choiceHandler.SelectMove(moves, _gameState, owner);
        if (moveTask.IsCompleted)
        {
            var playMove = moveTask.Result;
            var execTask = playMove.Execute(choiceHandler);
            if (!execTask.IsCompleted)
            {
                execTask.Wait();
            }
            hand.RemoveCard(_card);
            return Task.CompletedTask;
        }

        return ExecuteAsyncInternal(moveTask, choiceHandler, hand);
    }

    private async Task ExecuteAsyncInternal(Task<GameCommand> moveTask, IChoiceHandler choiceHandler, CardPlayerHand hand)
    {
        var playMove = await moveTask;
        await playMove.Execute(choiceHandler);
        hand.RemoveCard(_card);
    }

    public override GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer)
    {
        var card = cloneContainer.GetCloneForOriginalCard(_card);
        var clone = new GameCommand_PlayCard(card, gameState);
        return clone;
    }

    public override string GetDebugText()
    {
        return $"{_card.Data.Title} going to be placed";
    }
}
