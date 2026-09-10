using System.Collections.Generic;
using UnityEngine;

public class PawnContainerVisual : MonoBehaviour
{
    [SerializeField] private List<PawnVisual> pawnVisuals = new List<PawnVisual>();

    public void UpdateInfluence(CellInfluenceContainer influenceContainer)
    {
        var player = influenceContainer.LeaderPlayer;
        var influence = influenceContainer.LeaderInfluence;
        var hasOwner = player != null;
        var color = hasOwner ? player.Color : Color.white;

        for (int i = 0; i < pawnVisuals.Count; i++)
        {
            pawnVisuals[i].ShowHide(i < influence);
            pawnVisuals[i].SetColor(color);
        }
    }
}
