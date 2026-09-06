using UnityEngine;

public class GameCommand_Pass : GameCommand
{
    private CardPlayer _player;

    public GameCommand_Pass(CardPlayer player)
    {
        _player = player;
    }

    public override void Execute(IChoiceHandler choiceHandler)
    {
        _player.Passed = true;
        Debug.Log($"Passed: {_player.Title}");
    }
}
