using System;
using UnityEngine;

public class CardPlayer: IEquatable<CardPlayer>
{
    private CardPlayerHand _hand = new CardPlayerHand();
    private CardPlayerDeck _deck = new CardPlayerDeck();
    private string _title;
    private Color _color;
    private bool _mirror;
    private bool _passed;
    private int _index;

    public CardPlayerHand Hand => _hand;
    public CardPlayerDeck Deck => _deck;
    public string Title => _title;
    public Color Color => _color;
    public bool Mirror => _mirror;
    public int Index => _index;

    public bool Passed
    {
        get => _passed;
        set => _passed = value;
    }

    public CardPlayer(string title, Color color, bool mirror, int index)
    {
        _title = title;
        _color = color;
        _mirror = mirror;
        _index = index;
    }

    public CardPlayer(CardPlayer cloneTarget)
    {
        _title = cloneTarget.Title;
        _color = cloneTarget.Color;
        _mirror = cloneTarget.Mirror;
        _passed = cloneTarget.Passed;
        _index = cloneTarget.Index;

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

    public override bool Equals(object obj)
    {
        return Equals(obj as CardPlayer);
    }

    public bool Equals(CardPlayer other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return _index == other._index;
    }

    public override int GetHashCode()
    {
        return _index.GetHashCode();
    }
}
