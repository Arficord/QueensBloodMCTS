using UnityEngine;

public class Card
{
    private CardData _data;
    private CardLogic _logic;

    public Card(CardData data)
    {
        _data = data;
        _logic = _data.CardLogic;
    }
}
