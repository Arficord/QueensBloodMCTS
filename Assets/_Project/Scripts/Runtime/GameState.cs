using System;
using System.Collections.Generic;
using System.Linq;

public class GameState
{
    private BoardState _boardState;
    private List<CardPlayer> _players;
    private int _turnPlayerIndex;
    private bool _gameEnded;

    public Action<CardPlayer> onGameEnded;
    public BoardState BoardState => _boardState;
    public List<CardPlayer> Players => _players;
    public int TurnPlayerIndex => _turnPlayerIndex;
    public CardPlayer TurnPlayer => _players[_turnPlayerIndex];
    public bool IsGameEnded => _gameEnded;


    public GameState(BoardState boardState, List<CardPlayer> players)
    {
        _boardState = boardState;
        _players = players;
    }

    public GameState(GameState cloneTarget, out CloneContainer cloneContainer)
    {
        var players = cloneTarget.Players;
        _players = new List<CardPlayer>();
        cloneContainer = new CloneContainer();
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];
            var clonePlayer = new CardPlayer(player);
            _players.Add(clonePlayer);
            cloneContainer.SetCloneForOriginal(player, clonePlayer);
        }
        cloneContainer.SetPlayers(_players.ToArray());

        _boardState = new BoardState(cloneTarget.BoardState, cloneContainer);
        _turnPlayerIndex = cloneTarget._turnPlayerIndex;
        _gameEnded = cloneTarget._gameEnded;
    }

    public bool TryGetPlayerWithMostScore(out CardPlayer player, out int score)
    {
        player = null;
        var scoreMax = 0;
        var multipleMaxScores = false;

        foreach (var itemPlayer in _players)
        {
            var itemScore = _boardState.TryGetPlayerBoardScore(itemPlayer);

            if (itemScore == scoreMax)
            {
                multipleMaxScores = true;
                continue;
            }

            if (itemScore > scoreMax)
            {
                scoreMax = itemScore;
                player = itemPlayer;
                multipleMaxScores = false;
            }
        }

        if (multipleMaxScores)
        {
            player = null;
        }

        score = scoreMax;
        return player != null;
    }

    public void EndTurn()
    {
        if(IsAllPlayersPassed())
        {
            EndGame();
            return;
        }

        _turnPlayerIndex++;
        _turnPlayerIndex %= _players.Count;

        var turnPlayer = TurnPlayer;
        turnPlayer.Passed = false;
        turnPlayer.OnTurnStarted();
    }

    private void EndGame()
    {
        if(!TryGetPlayerWithMostScore(out var winner, out var score))
        {
            //Draw
        }

        _gameEnded = true;
        onGameEnded?.Invoke(winner);
    }

    private bool IsAllPlayersPassed()
    {
        for (int i = 0; i < _players.Count; i++)
        {
            if(!_players[i].Passed)
            {
                return false;
            }
        }

        return true;
    }

    public int GetInternalHash()
    {
        var hash = new HashCode();

        // Game State
        hash.Add(_gameEnded);
        hash.Add(_turnPlayerIndex);

        // Board State
        for (int y = 0; y < _boardState.Lines.Length; y++)
        {
            var line = _boardState.Lines[y];

            hash.Add(y);
            hash.Add(line.Cells.Length);

            for (int x = 0; x < line.Cells.Length; x++)
            {
                var cell = line.Cells[x];
                var influence = cell.InfluenceContainer;

                hash.Add(x);
                hash.Add(y);

                hash.Add(influence.CurrentInfluence);
                hash.Add(influence.LeaderPlayerIndex);

                var card = cell.Card;
                if(card != null)
                {
                    hash.Add(card.Data);
                }
            }
        }

        // Players State
        for (int p = 0; p < _players.Count; p++)
        {
            var player = _players[p];

            hash.Add(p);

            // Deck
            var deckCards = player.Deck.Cards;

            hash.Add(deckCards.Count);

            for (int i = 0; i < deckCards.Count; i++)
            {
                hash.Add(i);
                hash.Add(deckCards[i].Data);
            }

            // Hand
            var handCards = player.Hand.Cards;

            hash.Add(handCards.Count);

            for (int i = 0; i < handCards.Count; i++)
            {
                hash.Add(i);
                hash.Add(handCards[i].Data);
            }
        }

        return hash.ToHashCode();
    }
}
