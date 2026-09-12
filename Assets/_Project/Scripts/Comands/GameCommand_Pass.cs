using System.Threading.Tasks;
using UnityEngine;

public class GameCommand_Pass : GameCommand
{
    private CardPlayer _player;

    public GameCommand_Pass(CardPlayer player)
    {
        _player = player;
    }

    public override Task Execute(IChoiceHandler choiceHandler)
    {
        _player.Passed = true;
        return Task.CompletedTask;
    }

    public override GameCommand CloneForState(GameState gameState, CloneContainer cloneContainer)
    {
        var player = cloneContainer.GetCloneForOriginal(_player);
        var clone = new GameCommand_Pass(player);
        return clone;
    }
}
