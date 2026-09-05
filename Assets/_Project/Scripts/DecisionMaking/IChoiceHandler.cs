using System.Collections.Generic;
using System.Threading.Tasks;

public interface IChoiceHandler
{
    public Task<GameCommand> SelectMove(List<GameCommand> moves, GameState gameState, CardPlayer player);
}
