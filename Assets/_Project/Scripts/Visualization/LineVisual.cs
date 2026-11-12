using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LineVisual : MonoBehaviour
{
    [SerializeField] private List<TMP_Text> scoreLabels = new List<TMP_Text>();
    [SerializeField] private List<LineCellVisual> cellVisuals = new List<LineCellVisual>();

    public void Display(CardCellLine cellLine, GameState gameState)
    {
        DisplayCells(cellLine.Cells);
        DisplayScore(cellLine.ScoreContainer, gameState.Players);
    }

    private void DisplayCells(CardCell[] cells)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cellVisuals[i].Display(cells[i]);
        }
    }

    private void DisplayScore(LineScoreContainer scoreContainer, List<CardPlayer> players)
    {
        var maxScoreIndex = -1;
        var maxScore = int.MinValue;
        for (int i = 0; i < scoreLabels.Count; i++)
        {
            var score = scoreContainer.GetPlayerScore(players[i]);

            if(score > maxScore)
            {
                maxScore = score;
                maxScoreIndex = i;
            }
            else if( score == maxScore)
            {
                maxScoreIndex = -1;
            }

            scoreLabels[i].text = score.ToString();
            scoreLabels[i].color = Color.white;
        }

        if(maxScoreIndex >= 0)
        {
            scoreLabels[maxScoreIndex].color = players[maxScoreIndex].Color;
        }
    }
}
