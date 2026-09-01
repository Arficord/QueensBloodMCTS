using System;
using UnityEngine;

public class LineCellVisual : MonoBehaviour
{
    [SerializeField] private CardVisual cardVisual;
    [SerializeField] private MeshRenderer meshRenderer;

    public void Display(CardCell cardCell)
    {
        var card = cardCell.Card;
        cardVisual.Display(card);
        SetOwnerLook(card);
    }

    private void SetOwnerLook(Card card)
    {
        if (card == null)
        {
            meshRenderer.material.color = Color.white;
            return;
        }
        meshRenderer.material.color = card.Owner.Color;
    }
}
