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

        Debug.LogWarning("Command is currently choosing move randomly");
        var playMove = await choiceHandler.SelectMove(moves, _gameState, owner);
        playMove.Execute(choiceHandler);

        hand.RemoveCard(_card);
    }

    public override GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer)
    {
        Debug.LogError("DO not clone the card");
        var card = new Card(_card, cloneContainer);
        var clone = new GameCommand_PlayCard(card, gameState);
        return clone;
    }
}
