using UnityEngine;

public class CardPlayer
{
    private CardPlayerHand _hand = new CardPlayerHand();
    private string _title;
    private Color _color;
    private bool _mirror;
    private bool _passed;

    public CardPlayerHand Hand => _hand;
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
        _hand = new CardPlayerHand(_hand);
        foreach(var card in _hand.Cards)
        {
            card.Owner = this;
        }
    }
}
