using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private GameVisual gameVisual;
    [SerializeField] private CardData specificTestCard;
    [SerializeField] private List<DeckData> testDecks = new List<DeckData>();
    [SerializeField] private List<CardData> testCard = new List<CardData>();

    private const int DECK_SIZE = 15;
    private const int HAND_SIZE = 5;
    private Coroutine _playCoroutine;

    private void Awake()
    {
        _playCoroutine = StartCoroutine(PlayMultipleGames());
    }

    private void PopulateDeck(CardPlayer player0, CardPlayer player1, DeckData deck)
    {
        var cards = deck.Cards;
        for (int i = 0; i < cards.Count; i++)
        {
            var cardData = cards[^(i+1)];
            var playCard0 = new Card(cardData, player0);
            player0.Deck.AddCard(playCard0);
            var playCard1 = new Card(cardData, player1);
            player1.Deck.AddCard(playCard1);
        }

        for (int i = 0; i < 5; i++)
        {
            player0.TakeCardFromDeck();
            player1.TakeCardFromDeck();
        }
    }

    private void PopulateDeck(CardPlayer player0, CardPlayer player1)
    {
        for (int i = 0; i < DECK_SIZE; i++)
        {
            var cardData = GetRandomCardData();
            var playCard0 = new Card(cardData, player0);
            player0.Deck.AddCard(playCard0);
            var playCard1 = new Card(cardData, player1);
            player1.Deck.AddCard(playCard1);
        }

        for (int i = 0; i < 5; i++)
        {
            player0.TakeCardFromDeck();
            player1.TakeCardFromDeck();
        }
    }

    private void PopulateDeck(CardPlayer player)
    {
        for (int i = 0; i < DECK_SIZE; i++)
        {
            var playCard = new Card(GetRandomCardData(), player);
            //var playCard = new Card(specificTestCard, player);
            player.Deck.AddCard(playCard);
        }

        for (int i = 0; i < HAND_SIZE; i++)
        {
            player.TakeCardFromDeck();
        }
    }

    private void OnGameEnded(CardPlayer player)
    {
        //StopCoroutine(_playCoroutine);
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

    private IEnumerator PlayMultipleGames()
    {
        var fullExecution = System.Diagnostics.Stopwatch.StartNew();
        var iterations = 100;
        var wins = 0;
        var draws = 0;

        for (int i = 0; i < iterations; i++)
        {
            //Init
            var players = new List<CardPlayer>();

            var player0 = new CardPlayer("Player 0", Color.blue, false, 0);
            players.Add(player0);
            var player1 = new CardPlayer("Player 1", Color.red, true, 1);
            players.Add(player1);

            PopulateDeck(player0, player1, testDecks[0]);
            //PopulateDeck(player0);
            //PopulateDeck(player1);

            var boardState = new BoardState(3, 5);
            boardState.SetDefaultInfluences(player0, player1);

            var gameState = new GameState(boardState, players);
            gameState.onGameEnded += OnGameEnded;

            var mctsChoiceHandler = new MctsChoiceHandler();
            var randomChoiceHandler = new RandomChoiceHandler();

            var gameWatch = System.Diagnostics.Stopwatch.StartNew();
            yield return PlaySequence(gameState, mctsChoiceHandler, randomChoiceHandler);
            gameWatch.Stop();
            Debug.Log($"Game [{i}]: execution {gameWatch.ElapsedMilliseconds * 0.001f}");
            if(gameState.TurnPlayerIndex == 0)
            {
                wins++;
            }            
            if(gameState.TurnPlayerIndex == -1)
            {
                draws++;
            }
        }
        Debug.Log($"Full exection of [{wins}/{iterations}] ({(((float)wins)/iterations).ToString("P1")}) [{draws}]: takes {fullExecution.ElapsedMilliseconds * 0.001f}");
    }


    private IEnumerator PlaySequence(GameState gameState, IChoiceHandler choiceHandlerPlayer0, IChoiceHandler choiceHandlerPlayer1)
    {
        while (true)
        {
            //yield return new WaitForSeconds(5f);
            //yield return new WaitForSeconds(1f);
            gameVisual.Display(gameState);
            //yield return new WaitForSeconds(0.1f);

            var currentPlayer = gameState.TurnPlayer;
            var handler = gameState.TurnPlayerIndex == 0 ? choiceHandlerPlayer0 : choiceHandlerPlayer1;
            var playableCards = currentPlayer.Hand.GetCardPlayMoves(gameState);

            if (playableCards.Count != 0)
            {
                var moveWatch = System.Diagnostics.Stopwatch.StartNew();
                var moveSelectionTask = handler.SelectMove(playableCards, gameState, currentPlayer);

                yield return new WaitUntil(() => moveSelectionTask.IsCompleted);
                moveWatch.Stop();
                Debug.Log($"{currentPlayer.Title}: execution {moveWatch.ElapsedMilliseconds * 0.001}");
                var moveToPlay = moveSelectionTask.Result;
                var executeTask = moveToPlay.Execute(handler);
                yield return new WaitUntil(() => executeTask.IsCompleted);
            }
            else
            {
                var passMove = new GameCommand_Pass(currentPlayer);
                var executeTask = passMove.Execute(handler);
                yield return new WaitUntil(() => executeTask.IsCompleted);
            }

            gameVisual.Display(gameState);
            gameState.EndTurn();

            if (gameState.IsGameEnded)
            {
                break;
            }
        }
        Debug.Log("Ended");
    }
}
