using System;
using System.Collections.Generic;
using UnityEngine;

public class LineVisual : MonoBehaviour
{
    [SerializeField] private List<LineCellVisual> cellVisuals = new List<LineCellVisual>();

    public void Display(CardCellLine cellLine)
    {
        var cells = cellLine.Cells;
        for (int i = 0; i < cells.Length; i++)
        {
            cellVisuals[i].Display(cells[i]);
        }
    }
}
