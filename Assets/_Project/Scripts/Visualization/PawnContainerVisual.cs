using System.Collections.Generic;
using UnityEngine;

public class PawnContainerVisual : MonoBehaviour
{
    [SerializeField] private List<PawnVisual> pawnVisuals = new List<PawnVisual>();

    public void UpdateInfluence(CellInfluenceContainer influenceContainer)
    {
        var playerIndex = influenceContainer.LeaderPlayerIndex;
        var influence = influenceContainer.CurrentInfluence;
        var hasOwner = playerIndex > 0;
        var color = hasOwner ? (playerIndex == 1 ? Color.red : Color.white) : Color.blue;

        for (int i = 0; i < pawnVisuals.Count; i++)
        {
            pawnVisuals[i].ShowHide(i < influence);
            pawnVisuals[i].SetColor(color);
        }
    }
}
