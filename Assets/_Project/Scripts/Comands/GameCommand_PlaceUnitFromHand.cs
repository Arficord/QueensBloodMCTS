using System.Threading.Tasks;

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

    public override Task Execute(IChoiceHandler choiceHandler)
    {
        _placementCell.Card = _card;
        var logic = _card.Logic as CardLogic_Unit;
        logic.OnCardPlaced(_boardState, _card, _placementCell.Position.x, _placementCell.Position.y);
        return Task.CompletedTask;
    }

    public override GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer)
    {
        var card = cloneContainer.GetCloneForOriginalCard(_card);
        var boardState = gameState.BoardState;
        var pos = _placementCell.Position;
        var placementCell = boardState.Lines[pos.y].Cells[pos.x];
        var clone = new GameCommand_PlaceUnitFromHand(card, placementCell, boardState);
        return clone;
    }

    public override string GetDebugText()
    {
        return $"{_card.Data.Title} will be placed in ({_placementCell.Position.x}, {_placementCell.Position.y})";
    }
}
