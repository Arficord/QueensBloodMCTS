using System;
using System.Collections.Generic;

[Serializable]
public abstract class CardLogic
{
    public abstract bool CanBePlayed(Card card, GameState gameState);
    public abstract List<GameCommand> GetAwailablePlayMoves(Card card, GameState gameState);
}
