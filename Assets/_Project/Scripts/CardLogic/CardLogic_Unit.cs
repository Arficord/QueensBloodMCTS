using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CardLogic_Unit : CardLogic
{
    [SerializeField] private int requiredOccupation = 1;
    [SerializeField] private int power = 1;
    [SerializeField] private BoardInfluenceZone occupationZone;
    [SerializeReference][BaseClass] private List<UnitCardAbility> abilities = new List<UnitCardAbility>();

    public int RequiredOccupation { get => requiredOccupation; set => requiredOccupation = value; }
    public int Power => power;
    public BoardInfluenceZone OccupationZone => occupationZone;

    public override bool CanBePlayed(Card card, GameState gameState)
    {
        var owner = card.Owner;
        var lines = gameState.BoardState.Lines;
        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            var cells = lines[lineIndex].Cells;
            for (var cellIndex = 0; cellIndex < cells.Length; cellIndex++)
            {
                var cell = cells[cellIndex];
                if (!IsCellValidPlacement(owner, cell))
                {
                    continue;
                }

                return true;
            }
        }

        return false;
    }

    public override List<GameCommand> GetAwailablePlayMoves(Card card, GameState gameState)
    {
        var owner = card.Owner;
        var placements = GetValidPlacements(owner, gameState.BoardState);

        var moves = new List<GameCommand>();
        for (int i = 0; i < placements.Count; i++)
        {
            var move = new GameCommand_PlaceUnitFromHand(card, placements[i], gameState.BoardState);
            moves.Add(move);
        }

        return moves;
    }

    public void OnCardPlaced(BoardState boardState, Card card, int x, int y)
    {
        ChangeInfluence(boardState, card, x, y, 1);
        ChangeScore(boardState, card, x, y, power);
    }

    public void OnCardRemoved(BoardState boardState, Card card, int x, int y)
    {
        ChangeInfluence(boardState, card, x, y, -1);
        ChangeScore(boardState, card, x, y, -power);
    }

    private void ChangeInfluence(BoardState boardState, Card card, int x, int y, int change)
    {
        var owner = card.Owner;
        var zone = occupationZone;
        if (owner.Mirror)
        {
            zone = occupationZone.GetMirroredZoneHorizontal();
        }

        boardState.ApplyInfluencePattern(owner, zone, x, y, change);
    }

    private void ChangeScore(BoardState boardState, Card card, int x, int y, int change)
    {
        var owner = card.Owner;
        boardState.ChangeScore(owner, y, change);
    }

    private List<CardCell> GetValidPlacements(CardPlayer player, BoardState boardState)
    {
        var availablePlacements = new List<CardCell>();

        var lines = boardState.Lines;
        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            var cells = lines[lineIndex].Cells;
            for (var cellIndex = 0; cellIndex < cells.Length; cellIndex++)
            {
                var cell = cells[cellIndex];
                if(!IsCellValidPlacement(player, cell))
                {
                    continue;
                }

                availablePlacements.Add(cell);
            }
        }

        return availablePlacements;
    }

    private bool IsCellValidPlacement(CardPlayer player, CardCell cell)
    {
        if (cell.Card != null)
        {
            return false;
        }

        var influenceContainer = cell.InfluenceContainer;
        var leaderPlayerIndex = influenceContainer.LeaderPlayerIndex;

        if (leaderPlayerIndex < 0)
        {
            return false;
        }

        if (leaderPlayerIndex != player.Index)
        {
            return false;
        }

        if (requiredOccupation > influenceContainer.CurrentInfluence)
        {
            return false;
        }

        return true;
    }
}
