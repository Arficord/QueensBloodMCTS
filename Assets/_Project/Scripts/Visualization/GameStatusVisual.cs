using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameStatusVisual : MonoBehaviour
{
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private List<TMP_Text> playerPassStatuses = new List<TMP_Text>();

    private GameState _gameState;

    public void Display(GameState gameState)
    {
        Initialize(gameState);
        winnerText.gameObject.SetActive(false);
        var players = gameState.Players;
        for (int i = 0; i < playerPassStatuses.Count; i++)
        {
            var player = players[i];

            playerPassStatuses[i].gameObject.SetActive(player.Passed);
            playerPassStatuses[i].color = player.Color;
        }
    }

    private void Initialize(GameState gameState)
    {
        if (_gameState != null)
        {
            _gameState.onGameEnded -= OnGameEnded;
        }

        _gameState = gameState;
        gameState.onGameEnded += OnGameEnded;
    }

    private void OnGameEnded(CardPlayer player)
    {
        winnerText.gameObject.SetActive(true);
        if (player == null)
        {
            winnerText.text = $"DRAW";
            return;
        }

        winnerText.text = $"{player.Title} is a Winner";
    }
}
