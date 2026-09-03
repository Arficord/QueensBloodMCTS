using System.Collections.Generic;

public class Card
{
    private CardData _data;
    private CardLogic _logic;
    private CardPlayer _owner;

    public CardData Data { get => _data; set => _data = value; }
    public CardLogic Logic { get => _logic; set => _logic = value; }
    public CardPlayer Owner { get => _owner; set => _owner = value; }

    public Card(CardData data, CardPlayer owner)
    {
        _data = data;
        _logic = _data.CardLogic;
        _owner = owner;
    }

    public List<GameCommand> GetAwailablePlayMoves(CardPlayer player, GameState gameState)
    {
        return _logic.GetAwailablePlayMoves(player, gameState);
    }
}
