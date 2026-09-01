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
    }

    public void RemoveCard(int x, int y)
    {
        var cell = _lines[y].GetCell(x);
        cell.Card = null;
    }
}
