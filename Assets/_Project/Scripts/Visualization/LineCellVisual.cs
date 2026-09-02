using TMPro;
using UnityEngine;

public class LineCellVisual : MonoBehaviour
{
    [SerializeField] private CardVisual cardVisual;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private PawnContainerVisual pawnContainerVisual;
    [SerializeField] private TMP_Text debugText;

    public void Display(CardCell cardCell)
    {
        var card = cardCell.Card;
        cardVisual.Display(card);
        SetOwnerLook(card);

        pawnContainerVisual.UpdateInfluence(cardCell.InfluenceContainer);

        SetDebugInfo(cardCell);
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

    private void SetDebugInfo(CardCell cardCell)
    {
        var position = cardCell.Position;
        debugText.text = $"{position.ToString()}";
    }
}
