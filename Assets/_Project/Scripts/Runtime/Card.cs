public class Card
{
    private CardData _data;
    private CardLogic _logic;
    private CardPlayer _owner;

    public CardPlayer Owner { get => _owner; set => _owner = value; }
    public CardData Data { get => _data; set => _data = value; }

    public Card(CardData data, CardPlayer owner)
    {
        _data = data;
        _logic = _data.CardLogic;
        _owner = owner;
    }
}
