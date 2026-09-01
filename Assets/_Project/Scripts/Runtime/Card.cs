public class Card
{
    private CardData _data;
    private CardLogic _logic;

    public CardData Data { get => _data; set => _data = value; }

    public Card(CardData data)
    {
        _data = data;
        _logic = _data.CardLogic;
    }

}
