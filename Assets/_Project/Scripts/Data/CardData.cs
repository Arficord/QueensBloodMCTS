using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "Card Game/Card Data")]
public class CardData : ScriptableObject
{
    [SerializeField] private string title;
    [SpritePreview]
    [SerializeField] private Sprite cardSprite;
    [SerializeField] private FactionData faction;
    [SerializeReference][BaseClass] private CardLogic cardLogic;

    public string Title => title;
    public Sprite CardSprite => cardSprite;
    public FactionData Faction => faction;
    public CardLogic CardLogic => cardLogic;
}
