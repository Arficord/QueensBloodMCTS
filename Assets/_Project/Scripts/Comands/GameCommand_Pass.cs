using System.Threading.Tasks;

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

    public override string GetDebugText()
    {
        return $"{_player.Title} [{_player.Index}] Pass";
    }
}
