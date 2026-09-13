using System;
using System.Collections.Generic;

public class CloneContainer
{
    private CardPlayer[] clonePlayers;
    private Dictionary<CardPlayer, CardPlayer> originalToClonePlayerPair = new();
    private Dictionary<Card, Card> originalToCloneCardPair = new();

    public void SetPlayers(CardPlayer[] players)
    {
        clonePlayers = players;
    }

    public CardPlayer GetClonePlayer(int index)
    {
        return clonePlayers[index];
    }

    public CardPlayer GetCloneForOriginal(CardPlayer clone)
    {
        if(clone == null)
        {
            return null;
        }

        return originalToClonePlayerPair[clone];
    }

    public void SetCloneForOriginal(CardPlayer original, CardPlayer clone)
    {
        originalToClonePlayerPair[original] = clone;

        var originalHandCards = original.Hand.Cards;
        var cloneHandCards = clone.Hand.Cards;
        for(int i = 0; i < originalHandCards.Count; i++)
        {
            SetCloneForOriginalCard(originalHandCards[i], cloneHandCards[i]);
        }

        var originalDeckCards = original.Deck.Cards;
        var cloneDeckCards = clone.Deck.Cards;
        for (int i = 0; i < originalHandCards.Count; i++)
        {
            SetCloneForOriginalCard(originalDeckCards[i], cloneDeckCards[i]);
        }
    }
    
    public Card GetCloneForOriginalCard(Card clone)
    {
        if(clone == null)
        {
            return null;
        }

        return originalToCloneCardPair[clone];
    }

    public void SetCloneForOriginalCard(Card original, Card clone)
    {
        originalToCloneCardPair[original] = clone;
    }
}
