using System.Collections.Generic;

public class GameState
{
    private BoardState _boardState;
    private List<CardPlayer> _players;
    private int _turnPlayerIndex;

    public BoardState BoardState => _boardState;
    public List<CardPlayer> Players => _players;
    public CardPlayer TurnPlayer => _players[_turnPlayerIndex];

    public GameState(BoardState boardState, List<CardPlayer> players)
    {
        _boardState = boardState;
        _players = players;
    }

    public void NextTurn()
    {
        _turnPlayerIndex++;
        _turnPlayerIndex %= _players.Count;
    }
}
