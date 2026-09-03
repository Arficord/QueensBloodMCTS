public class GameCommand_PlaceUnitFromHand : GameCommand
{
    private Card _card;
    private CardCell _placementCell;

    public GameCommand_PlaceUnitFromHand(Card card, CardCell placementCell)
    {
        _card = card;
        _placementCell = placementCell;
    }

    public override void Execute()
    {
        _placementCell.Card = _card;
    }
}
