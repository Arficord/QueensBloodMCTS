using System.Collections.Generic;

public class CardPlayerDeck
{
    private List<Card> _cards = new List<Card>();

    public List<Card> Cards => _cards;

    public CardPlayerDeck()
    {
    }

    public CardPlayerDeck(CardPlayerDeck copyTarget)
    {
        _cards = new List<Card>();

        var cards = copyTarget.Cards;
        for (int i = 0; i < cards.Count; i++)
        {
            _cards.Add(new Card(cards[i]));
        }
    }

    public bool TryTakeCard(out Card card)
    {
        if (_cards.Count <= 0)
        {
            card = null;
            return false;
        }

        card = _cards[^1];
        _cards.RemoveAt(_cards.Count - 1);
        return true;
    }

    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    public void RemoveCard(Card card)
    {
        _cards.Remove(card);
    }

    public void Shuffle()
    {
        _cards.Shuffle();
    }
}
