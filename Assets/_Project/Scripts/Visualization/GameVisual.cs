using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameVisual : MonoBehaviour
{
    [SerializeField] private TMP_Text turnPlayerLabel;
    [SerializeField] private BoardVisual boardVisual;
    [SerializeField] private GameStatusVisual gameStateVisual;
    [SerializeField] private List<CardPlayerHandVisual> handVisuals;

    public void Display(GameState gameState)
    {
        DisplayTurnLabel(gameState.TurnPlayer);
        boardVisual.DisplayState(gameState.BoardState, gameState);
        gameStateVisual.Display(gameState);

        var players = gameState.Players;
        for (int i = 0; i < players.Count; i++)
        {
            handVisuals[i].Display(players[i].Hand);
        }
    }

    private void DisplayTurnLabel(CardPlayer cardPlayer)
    {
        turnPlayerLabel.text = cardPlayer.Title;
        turnPlayerLabel.color = cardPlayer.Color;
    }
}
