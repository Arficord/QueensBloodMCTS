using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardVisual : MonoBehaviour
{
    [SerializeField] private CardData testCardData;
    [SerializeField] private Image cardImage;

    private void OnValidate()
    {
        if(!Application.isPlaying)
        {
            return;
        }

        if(testCardData == null)
        {
            return;
        }
        UpdateCardLook(testCardData);
    }

    public void UpdateCardLook(CardData cardData)
    {
        cardImage.sprite = cardData.CardSprite;
    }
}
