using System;
using UnityEngine;

public class LineCellVisual : MonoBehaviour
{
    [SerializeField] private CardVisual cardVisual;

    public void Display(CardCell cardCell)
    {
        var card = cardCell.Card;
        cardVisual.Display(card);
    }
}
