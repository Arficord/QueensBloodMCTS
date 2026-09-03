using System.Collections.Generic;

public class GameState
{
    private BoardState _boardState;
    private List<CardPlayer> _players;

    public BoardState BoardState => _boardState;
    public List<CardPlayer> Players => _players;

    public GameState(BoardState boardState, List<CardPlayer> players)
    {
        _boardState = boardState;
        _players = players;
    }
}
