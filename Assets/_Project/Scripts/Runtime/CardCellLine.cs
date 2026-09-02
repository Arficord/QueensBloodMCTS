public class CardCellLine
{
    private CardCell[] cells;
    public CardCell[] Cells { get => cells; set => cells = value; }

    public CardCellLine(int lineIndex, int cellCount)
    {
        cells = new CardCell[cellCount];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = new CardCell(i, lineIndex);
        }
    }

    public CardCell GetCell(int x)
    {
        return cells[x];
    }
}
