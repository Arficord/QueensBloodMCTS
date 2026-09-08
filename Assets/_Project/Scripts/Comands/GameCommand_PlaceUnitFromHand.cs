using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class GameCommand_PlaceUnitFromHand : GameCommand
{
    private Card _card;
    private CardCell _placementCell;
    private BoardState _boardState;

    public GameCommand_PlaceUnitFromHand(Card card, CardCell placementCell, BoardState boardState)
    {
        _card = card;
        _placementCell = placementCell;
        _boardState = boardState;
    }

    public override void Execute(IChoiceHandler choiceHandler)
    {
        _placementCell.Card = _card;
        var logic = _card.Logic as CardLogic_Unit;
        logic.OnCardPlaced(_boardState, _card, _placementCell.Position.x, _placementCell.Position.y);
    }

    public override GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer)
    {
        Debug.LogError("DO not clone the card");
        var card = new Card(_card, cloneContainer);
        var boardState = gameState.BoardState;
        var pos = _placementCell.Position;
        var placementCell = boardState.Lines[pos.y].Cells[pos.x];
        var clone = new GameCommand_PlaceUnitFromHand(card, placementCell, boardState);
        return clone;
    }
}
