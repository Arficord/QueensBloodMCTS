using System;

public class BoardState
{
    private CardCellLine[] _lines;
    public CardCellLine[] Lines { get => _lines; set => _lines = value; }

    public BoardState(int lines, int columns)
    {
        var cardLines = new CardCellLine[lines];

        for (int i = 0; i < cardLines.Length; i++)
        {
            cardLines[i] = new CardCellLine(i, columns);
        }

        _lines = cardLines;
    }

    public BoardState(BoardState cloneTarget, CloneContainer cloneContainer)
    {
        var lines = cloneTarget.Lines;
        _lines = new CardCellLine[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            _lines[i] = new CardCellLine(lines[i], cloneContainer);
        }
    }

    public void RemoveCard(int x, int y)
    {
        var cell = _lines[y].GetCell(x);
        var card = cell.Card;
        cell.Card = null;
        var logic = card.Logic as CardLogic_Unit;
        logic.OnCardRemoved(this, card, x, y);
    }

    public void SetDefaultInfluences(CardPlayer player0, CardPlayer player1)
    {
        for (int i = 0; i < _lines.Length; i++)
        {
            var line = _lines[i];
            line.Cells[0].InfluenceContainer.ChangeInfluenceBy(player0, 1);
            line.Cells[^1].InfluenceContainer.ChangeInfluenceBy(player1, 1);
        }
    }

    public void ApplyInfluencePattern(CardPlayer player, BoardInfluenceZone zone, int x, int y, int change)
    {
        for (int zoneX = 0; zoneX < zone.Width; zoneX++)
        {
            for (int zoneY = 0; zoneY < zone.Height; zoneY++)
            {
                if (zone.GetInfluenceAtPosition(zoneX, zoneY))
                {
                    //ApplyInfluenceInPosition(player, zone, zoneX + x, zoneY + y, change);
                    var posX = x + zoneX - zone.Width/2;
                    var posY = y + zoneY - zone.Height/2;
                    ApplyInfluenceInPosition(player, zone, posX, posY, change);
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

    public void ChangeScore(CardPlayer owner, int y, int change)
    {
        if (y < 0 || y >= _lines.Length)
        {
            return;
        }

        _lines[y].ScoreContainer.ChangeScoreBy(owner, change);
    }

    public int TryGetPlayerBoardScore(CardPlayer player)
    {
        var score = 0;

        for (int i = 0; i < _lines.Length; i++)
        {
            var line = _lines[i];
            var scoreContainer = line.ScoreContainer; ;
            if (!scoreContainer.GetPlayerWithMostScore(out var lineWinnerIndex, out int lineScore))
            {
                continue;
            }

            if(lineWinnerIndex != player.Index)
            {
                continue;
            }

            score += lineScore;
        }

        return score;
    }
}
