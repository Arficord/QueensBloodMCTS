using System.Collections.Generic;

public class CardPlayerHand
{
    private List<Card> _cards = new List<Card>();

    public List<Card> Cards => _cards;

    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    public void RemoveCard(Card card)
    {
        _cards.Remove(card);
    }
}
