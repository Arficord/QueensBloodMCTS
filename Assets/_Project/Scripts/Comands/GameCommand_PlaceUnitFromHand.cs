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
}
