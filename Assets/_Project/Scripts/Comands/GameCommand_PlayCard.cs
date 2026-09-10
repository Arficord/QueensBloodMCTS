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

    public override async void Execute(IChoiceHandler choiceHandler)
    {
        var owner = _card.Owner;
        var hand = owner.Hand;

        var moves = _card.GetAwailablePlayMoves(_card, _gameState);

        if(moves == null || moves.Count == 0)
        {
            Debug.LogWarning("No valid moves");
            return;
        }

        var playMove = await choiceHandler.SelectMove(moves, _gameState, owner);
        playMove.Execute(choiceHandler);

        hand.RemoveCard(_card);
    }

    public override GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer)
    {
        var card = cloneContainer.GetCloneForOriginalCard(_card);
        var clone = new GameCommand_PlayCard(card, gameState);
        return clone;
    }
}
