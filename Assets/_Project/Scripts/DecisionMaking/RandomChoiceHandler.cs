using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class RandomChoiceHandler : IChoiceHandler
{
    public Task<GameCommand> SelectMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        var executeMove = moves[Random.Range(0, moves.Count)];
        return Task.FromResult(executeMove);
    }
}
