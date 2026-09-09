using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private GameVisual gameVisual;
    [SerializeField] private CardData specificTestCard;
    [SerializeField] private List<CardData> testCard = new List<CardData>();

    private Coroutine _playCoroutine;

    private void Awake()
    {
        //Init
        var players = new List<CardPlayer>();

        var player0 = new CardPlayer("Player 0", Color.blue, false);
        players.Add(player0);
        var player1 = new CardPlayer("Player 1", Color.red, true);
        players.Add(player1);

        var boardState = new BoardState(3, 5);
        boardState.SetDefaultInfluences(player0, player1);

        var gameState = new GameState(boardState, players);
        gameState.onGameEnded += OnGameEnded;
        //Ai
        //var choiceHandler = new RandomChoiceHandler();
        var choiceHandler = new MctsChoiceHandler();

        //Test itself
        //player0.Hand.AddCard(new Card(GetRandomCardData(), player0));
        //player0.Hand.AddCard(new Card(GetRandomCardData(), player0));
        //player0.Hand.AddCard(new Card(GetRandomCardData(), player0));

        //var playCard = new Card(specificTestCard, player1);
        //player1.Hand.AddCard(playCard);
        //player1.Hand.AddCard(new Card(GetRandomCardData(), player1));


        //var playCardMove = new GameCommand_PlayCard(playCard, gameState);
        //playCardMove.Execute(randomChoiceHandler);

        //gameVisual.Display(gameState);

        _playCoroutine = StartCoroutine(PlaySequence(gameState, choiceHandler));
    }

    private void OnGameEnded(CardPlayer player)
    {
        StopCoroutine(_playCoroutine);
        if(player == null)
        {
            Debug.Log("Game Ended: DRAW");
            return;
        }
        Debug.Log($"Game Ended: {player.Title} is a WINNER");
    }

    private CardData GetRandomCardData()
    {
        var cardData = testCard[Random.Range(0, testCard.Count)];
        return cardData;
    }

    private IEnumerator PlaySequence(GameState gameState, IChoiceHandler choiceHandler)
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            var currentPlayer = gameState.TurnPlayer;

            var playCard = new Card(specificTestCard, currentPlayer);
            currentPlayer.Hand.AddCard(playCard);
            gameVisual.Display(gameState);
            yield return new WaitForSeconds(0.1f);

            var playableCards = currentPlayer.Hand.GetCardPlayMoves(gameState);

            if (playableCards.Count != 0)
            {
                var moveSelectionTask = choiceHandler.SelectMove(playableCards, gameState, currentPlayer);
                yield return new WaitUntil(() => moveSelectionTask.IsCompleted);
                var moveToPlay = moveSelectionTask.Result;
                moveToPlay.Execute(choiceHandler);
            }
            else
            {
                var passMove = new GameCommand_Pass(currentPlayer);
                passMove.Execute(choiceHandler);
            }

            gameVisual.Display(gameState);
            gameState.EndTurn();
        }
    }
}
