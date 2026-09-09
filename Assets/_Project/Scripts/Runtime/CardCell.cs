using UnityEngine;

public class CardCell
{
    private Vector2Int _position;
    private CellInfluenceContainer _influenceContainer = new CellInfluenceContainer();
    private Card _card;

    public Vector2Int Position => _position;
    public CellInfluenceContainer InfluenceContainer { get => _influenceContainer; set => _influenceContainer = value; }
    public Card Card { get => _card; set => _card = value; }

    public CardCell(int x, int y)
    {
        _position = new Vector2Int(x, y);
    }

    public CardCell(CardCell cardCell, CloneContainer cloneContainer)
    {
        _position = cardCell.Position;
        _influenceContainer = new CellInfluenceContainer(cardCell._influenceContainer, cloneContainer);
        if(cardCell.Card != null)
        {
            _card = new Card(cardCell.Card, cloneContainer);
        }
    }
}
