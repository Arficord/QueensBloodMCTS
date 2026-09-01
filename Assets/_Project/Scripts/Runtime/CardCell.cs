using System.Collections.Generic;
using UnityEngine;

public class CardCell
{
    private Card _card;
    private CellInfluenceContainer _influenceContainer = new CellInfluenceContainer();

    public Card Card { get => _card; set => _card = value; }
    public CellInfluenceContainer InfluenceContainer { get => _influenceContainer; set => _influenceContainer = value; }
}
