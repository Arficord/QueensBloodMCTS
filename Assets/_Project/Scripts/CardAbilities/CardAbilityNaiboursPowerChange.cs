using System;
using UnityEngine;

[Serializable]
public class UnitCardAbility_NeighborsPowerChange : UnitCardAbility
{
    [SerializeField] protected bool revertOnDeath;
    [SerializeField] protected bool affectAllies;
    [SerializeField] protected bool affectEnemies;
    [SerializeField] protected int powerChange;
    [SerializeField] protected BoardInfluenceZone influenceZone;
}
