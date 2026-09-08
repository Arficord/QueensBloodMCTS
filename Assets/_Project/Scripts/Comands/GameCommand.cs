using System;

public abstract class GameCommand
{
    public abstract void Execute(IChoiceHandler choiceHandler);

    public abstract GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer);
}
