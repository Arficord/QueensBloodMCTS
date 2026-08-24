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
}
