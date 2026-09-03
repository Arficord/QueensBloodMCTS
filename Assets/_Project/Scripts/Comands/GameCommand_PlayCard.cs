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

    public override void Execute()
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
        var executeMove = moves[Random.Range(0, moves.Count)];
        executeMove.Execute();

        hand.RemoveCard(_card);
    }
}
