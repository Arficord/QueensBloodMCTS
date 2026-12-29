using System;

public class ImperfectionHelper
{
    private Random _random = new Random();
    private CardDatabase _cardDatabase;

    public ImperfectionHelper(CardDatabase cardDatabase)
    {
        _cardDatabase = cardDatabase;
    }

    public ImperfectionHelper(ImperfectionHelper imperfectionHelper)
        :this(imperfectionHelper._cardDatabase)
    {
    }

    public void ImperfectionatePlayer(CardPlayer gameStatePlayer, float probability = 1f)
    {
        ImperfectionateHand(gameStatePlayer, probability);
        ImperfectionateDeck(gameStatePlayer, probability);
    }

    public void ImperfectionateHand(CardPlayer gameStatePlayer, float probability)
    {
        var hand = gameStatePlayer.Hand.Cards;
        for (int i = 0; i < hand.Count; i++)
        {
            if (_random.NextDouble() < probability)
            {
                var newCard = new Card(_cardDatabase.GetRandomCard(_random), gameStatePlayer);
                hand[i] = newCard;
            }
        }
    }

    public void ImperfectionateDeck(CardPlayer gameStatePlayer, float probability)
    {
        var deck = gameStatePlayer.Deck.Cards;
        for (int i = 0; i < deck.Count; i++)
        {
            var roll = _random.NextDouble();
            if (roll < probability)
            {
                deck[i] = new Card(_cardDatabase.GetRandomCard(_random), gameStatePlayer);
            }
        }
    }

    public void RandomizeDeckOrder(CardPlayerDeck deck, float probability = 1f)
    {
        var roll = _random.NextDouble();
        if (roll < probability)
        {
            deck.Shuffle();
        }
    }
}
