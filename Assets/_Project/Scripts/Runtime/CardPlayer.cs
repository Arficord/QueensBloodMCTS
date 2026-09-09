using System;
using UnityEngine;

public class CardPlayer
{
    private CardPlayerHand _hand = new CardPlayerHand();
    private CardPlayerDeck _deck = new CardPlayerDeck();
    private string _title;
    private Color _color;
    private bool _mirror;
    private bool _passed;

    public CardPlayerHand Hand => _hand;
    public CardPlayerDeck Deck => _deck;
    public string Title => _title;
    public Color Color => _color;
    public bool Mirror => _mirror;
    public bool Passed
    {
        get => _passed;
        set => _passed = value;
    }

    public CardPlayer(string title, Color color, bool mirror)
    {
        _title = title;
        _color = color;
        _mirror = mirror;
    }

    public CardPlayer(CardPlayer cloneTarget)
    {
        _title = cloneTarget.Title;
        _color = cloneTarget.Color;
        _mirror = cloneTarget.Mirror;
        _passed = cloneTarget.Passed;

        _hand = new CardPlayerHand(cloneTarget.Hand);
        foreach(var card in _hand.Cards)
        {
            card.Owner = this;
        }

        _deck = new CardPlayerDeck(cloneTarget.Deck);
        foreach (var card in _deck.Cards)
        {
            card.Owner = this;
        }
    }

    public void OnTurnStarted()
    {
        TakeCardFromDeck();
    }

    public void TakeCardFromDeck()
    {
        if (!_deck.TryTakeCard(out var card))
        {
            Debug.LogWarning("Failed to get card from deck. But no specific logic added in that case");
            return;
        }
        _hand.AddCard(card);
    }
}
