using UnityEngine;

public class CardPlayer
{
    private string _title;
    private Color _color;

    public string Title => _title;
    public Color Color => _color;

    public CardPlayer(string title, Color color)
    {
        _title = title;
        _color = color;
    }
}
