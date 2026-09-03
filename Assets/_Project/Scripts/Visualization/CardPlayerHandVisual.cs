using System;
using System.Collections.Generic;
using UnityEngine;

public class CardPlayerHandVisual : MonoBehaviour
{
    [SerializeField] private List<CardVisual> cardVisuals = new List<CardVisual>();

    public void Display(CardPlayerHand hand)
    {
        var handCards = hand.Cards;
        for (int i = 0; i < cardVisuals.Count; i++)
        {
            var card = i < handCards.Count ? handCards[i] : null;
            cardVisuals[i].Display(card);
        }
    }
}