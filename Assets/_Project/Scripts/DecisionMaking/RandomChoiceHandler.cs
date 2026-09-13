using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class RandomChoiceHandler : IChoiceHandler
{
    [ThreadStatic]
    private static Random _threadRandom;

    private static Random RandomInstance => _threadRandom ??= new Random(Environment.TickCount ^ System.Threading.Thread.CurrentThread.ManagedThreadId);

    public Task<GameCommand> SelectMove(List<GameCommand> moves, GameState gameState, CardPlayer player)
    {
        var executeMove = moves[RandomInstance.Next(0, moves.Count)];
        return Task.FromResult(executeMove);
    }
}

