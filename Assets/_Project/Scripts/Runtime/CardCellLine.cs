public class CardCellLine
{
    private CardCell[] _cells;
    private LineScoreContainer _scoreContainer = new();

    public CardCell[] Cells => _cells;
    public LineScoreContainer ScoreContainer => _scoreContainer;

    public CardCellLine(int lineIndex, int cellCount)
    {
        _cells = new CardCell[cellCount];
        for (int i = 0; i < _cells.Length; i++)
        {
            _cells[i] = new CardCell(i, lineIndex);
        }
    }

    public CardCell GetCell(int x)
    {
        return _cells[x];
    }
}
