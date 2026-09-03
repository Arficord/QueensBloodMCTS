using System.Collections.Generic;
using UnityEngine;

public class GameVisual : MonoBehaviour
{
    [SerializeField] private List<CardPlayerHandVisual> handVisuals;
    [SerializeField] private BoardVisual boardVisual;

    public void Display(GameState gameState)
    {
        boardVisual.DisplayState(gameState.BoardState);

        var players = gameState.Players;
        for (int i = 0; i < players.Count; i++)
        {
            handVisuals[i].Display(players[i].Hand);
        }
    }
}
