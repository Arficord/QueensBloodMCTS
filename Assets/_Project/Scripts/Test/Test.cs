using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private BoardVisual boardVisual;
    [SerializeField] private CardData testCard;
    [SerializeField] private Vector2Int placePosition;

    private void Awake()
    {
        var boardState = new BoardState(3, 5);

        var card = new Card(testCard);
        boardState.PlaceCard(card, placePosition.x, placePosition.y);
        boardState.PlaceCard(card, 0, 2);

        boardVisual.DisplayState(boardState);
    }
}
