using System.Collections.Generic;
using UnityEngine;

public class CardPlayerHand
{
    private List<Card> _cards = new List<Card>();

    public CardPlayerHand()
    {
    }

    public CardPlayerHand(CardPlayerHand copyTarget)
    {
        _cards = new List<Card>();

        var cards = copyTarget.Cards;
        for (int i = 0; i < cards.Count; i++)
        {
            _cards.Add(new Card(cards[i]));
        }
    }

    public List<Card> Cards => _cards;

    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    public void RemoveCard(Card card)
    {
        _cards.Remove(card);
    }

    public List<GameCommand> GetAllCardPlayMoves(GameState gameState)
    {
        var playableCards = GetAllPlayableCards(gameState);
        var moves = new List<GameCommand>();
        for (int i = 0; i < playableCards.Count; i++)
        {
            var card = playableCards[i];
            moves.Add(new GameCommand_PlayCard(card, gameState));
        }

        return moves;
    }

    public List<Card> GetAllPlayableCards(GameState gameState)
    {
        var playableCards = new List<Card>();

        for (int i = 0; i < _cards.Count; i++)
        {
            var card = _cards[i];

            if (card.CanBePlayed(card, gameState))
            {
                playableCards.Add(card);
            }
        }

        return playableCards;
    }

    public List<GameCommand> GetUniqueCardPlayMoves(GameState gameState)
    {
        var playableCards = GetUniquePlayableCards(gameState);
        var moves = new List<GameCommand>();
        for (int i = 0; i < playableCards.Count; i++)
        {
            var card = playableCards[i];
            moves.Add(new GameCommand_PlayCard(card, gameState));
        }

        return moves;
    }

    public List<Card> GetUniquePlayableCards(GameState gameState)
    {
        var playableCards = new List<Card>();

        for (int i = 0; i < _cards.Count; i++)
        {
            var card = _cards[i];

            if(playableCards.Exists(i => i.Data == card.Data))
            {
                continue;
            }

            if (card.CanBePlayed(card, gameState))
            {
                playableCards.Add(card);
            }
        }

        return playableCards;
    }
}
