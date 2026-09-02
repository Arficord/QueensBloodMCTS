using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private BoardVisual boardVisual;
    [SerializeField] private CardData specificTestCard;
    [SerializeField] private List<CardData> testCard = new List<CardData>();

    private void Awake()
    {
        var player0 = new CardPlayer("Player 0", Color.blue, false);
        var player1 = new CardPlayer("Player 1", Color.red, true);

        var boardState = new BoardState(3, 5);

        //boardState.PlaceCard(new Card(specificTestCard, player0), 0, 0);
        //boardState.PlaceCard(new Card(specificTestCard, player0), 2, 0);
        boardState.PlaceCard(new Card(specificTestCard, player0), 1, 1);
        boardState.PlaceCard(new Card(specificTestCard, player1), 3, 1);

        //boardState.PlaceCard(new Card(GetRandomCardData(), player0), 0, 1);
        //boardState.PlaceCard(new Card(GetRandomCardData(), player0), 0, 2);
        //boardState.PlaceCard(new Card(GetRandomCardData(), player0), 1, 1);

        //boardState.PlaceCard(new Card(GetRandomCardData(), player1), 4, 0);
        //boardState.PlaceCard(new Card(GetRandomCardData(), player1), 4, 1);
        //boardState.PlaceCard(new Card(GetRandomCardData(), player1), 3, 1);

        boardVisual.DisplayState(boardState);
    }

    private CardData GetRandomCardData()
    {
        var cardData = testCard[Random.Range(0, testCard.Count)];
        return cardData;
    }
}
