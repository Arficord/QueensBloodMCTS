using UnityEngine;
using UnityEngine.UI;

public class CardVisual : MonoBehaviour
{
    [SerializeField] private Image cardImage;

    public void Display(CardData cardData)
    {
        cardImage.sprite = cardData.CardSprite;
    }

    public void Display(Card card)
    {
        if(card == null)
        {
            ClearDisplay();
            return;
        }

        Display(card.Data);
    }

    private void ClearDisplay()
    {
        cardImage.sprite = null;
    }
}
