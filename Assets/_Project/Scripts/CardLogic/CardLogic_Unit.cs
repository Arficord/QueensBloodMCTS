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

    public void OnCardPlaced(BoardState boardState, Card card, int x, int y)
    {
        ChangeInfluence(boardState, card, x, y, 1);
    }

    public void OnCardRemoved(BoardState boardState, Card card, int x, int y)
    {
        ChangeInfluence(boardState, card, x, y, -1);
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
}
