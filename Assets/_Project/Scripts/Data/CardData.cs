using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "Card Game/Card Data")]
public class CardData : ScriptableObject
{
    [SerializeField] private string title;
    [SpritePreview]
    [SerializeField] private Sprite cardSprite;
    [SerializeReference][BaseClass] private CardLogic cardLogic;

    public string Title => title;
    public Sprite CardSprite => cardSprite;
    public CardLogic CardLogic => cardLogic;
}
