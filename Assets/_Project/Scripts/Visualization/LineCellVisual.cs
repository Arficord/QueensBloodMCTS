using UnityEngine;

public class LineCellVisual : MonoBehaviour
{
    [SerializeField] private CardVisual cardVisual;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private PawnContainerVisual pawnContainerVisual;

    public void Display(CardCell cardCell)
    {
        var card = cardCell.Card;
        cardVisual.Display(card);
        SetOwnerLook(card);

        pawnContainerVisual.UpdateInfluence(cardCell.InfluenceContainer);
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
