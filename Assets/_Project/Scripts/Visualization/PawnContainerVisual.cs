using System.Collections.Generic;
using UnityEngine;

public class PawnContainerVisual : MonoBehaviour
{
    [SerializeField] private List<PawnVisual> pawnVisuals = new List<PawnVisual>();

    public void UpdateInfluence(CellInfluenceContainer influenceContainer)
    {
        var hasOwner = influenceContainer.GetPlayerWithMostInfluence(out var player, out var influence);
        var color = hasOwner ? player.Color : Color.white;

        for (int i = 0; i < pawnVisuals.Count; i++)
        {
            pawnVisuals[i].ShowHide(i < influence);
            pawnVisuals[i].SetColor(color);
        }
    }
}
