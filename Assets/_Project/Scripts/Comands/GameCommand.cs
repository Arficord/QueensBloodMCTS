using System;
using System.Threading.Tasks;

public abstract class GameCommand
{
    public abstract Task Execute(IChoiceHandler choiceHandler);

    public abstract GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer);

    public abstract string GetDebugText();
}
