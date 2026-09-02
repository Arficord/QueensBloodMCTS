public class BoardState
{
    private CardCellLine[] _lines;
    public CardCellLine[] Lines { get => _lines; set => _lines = value; }

    public BoardState(int lines, int columns)
    {
        var cardLines = new CardCellLine[lines];

        for (int i = 0; i < cardLines.Length; i++)
        {
            cardLines[i] = new CardCellLine(columns);
        }

        _lines = cardLines;
    }

    public void PlaceCard(Card card, int x, int y)
    {
        var cell = _lines[y].GetCell(x);
        cell.Card = card;
        var logic = card.Logic as CardLogic_Unit;
        logic.OnCardPlaced(this, card, x, y);
    }

    public void RemoveCard(int x, int y)
    {
        var cell = _lines[y].GetCell(x);
        var card = cell.Card;
        cell.Card = null;
        var logic = card.Logic as CardLogic_Unit;
        logic.OnCardRemoved(this, card, x, y);
    }

    public void ApplyInfluencePattern(CardPlayer player, BoardInfluenceZone zone, int change)
    {
        for (int x = 0; x < zone.Width; x++)
        {
            for (int y = 0; y < zone.Height; y++)
            {
                if(zone.GetInfluenceAtPosition(x, y))
                {
                    ApplyInfluenceInPosition(player, zone, x, y, change);
                }
            }
        }
    }

    public void ApplyInfluenceInPosition(CardPlayer player, BoardInfluenceZone zone, int x, int y, int change)
    {
        if(y < 0 || y >= _lines.Length)
        {
            return;
        }

        var line = _lines[y];

        if(x < 0 || x >= line.Cells.Length)
        {
            return;
        }

        line.GetCell(x).InfluenceContainer.ChangeInfluenceBy(player, change);
    }
}
