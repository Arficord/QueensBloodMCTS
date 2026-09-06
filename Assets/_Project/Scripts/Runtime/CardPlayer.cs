using UnityEngine;

public class CardPlayer
{
    private CardPlayerHand _hand = new CardPlayerHand();
    private string _title;
    private Color _color;
    private bool _mirror;
    internal bool Passed;

    public CardPlayerHand Hand => _hand;
    public string Title => _title;
    public Color Color => _color;
    public bool Mirror => _mirror;

    public CardPlayer(string title, Color color, bool mirror)
    {
        _title = title;
        _color = color;
        _mirror = mirror;
    }
}
