using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    [SerializeField] private GameVisual gameVisual;
    [SerializeField] private CardData specificTestCard;
    [SerializeField] private List<DeckData> testDecks = new List<DeckData>();
    [SerializeField] private CardData oneTestCard;
    [SerializeField] private CardDatabase cardDatabase;
    [SerializeField] private int testIterations = 500;
    [SerializeField] private int probabilityCheckMoveIterations = 1000;

    private const int DECK_SIZE = 15;
    private const int HAND_SIZE = 5;
    private Coroutine _playCoroutine;

    private void Awake()
    {
        Application.runInBackground = true;
        _playCoroutine = StartCoroutine(PlayMultipleGames());
    }

    private void PrepareTestBoardState(CardPlayer player0, CardPlayer player1, GameState gameState)
    {
        PlaceTestCard(oneTestCard, player0, gameState, 0, 0);
        PlaceTestCard(oneTestCard, player0, gameState, 0, 1);
        PlaceTestCard(oneTestCard, player0, gameState, 0, 2);

        PlaceTestCard(oneTestCard, player0, gameState, 1, 0);
        PlaceTestCard(oneTestCard, player0, gameState, 1, 1);
        PlaceTestCard(oneTestCard, player0, gameState, 1, 2);

        PlaceTestCard(oneTestCard, player0, gameState, 2, 0);
        //empty
        PlaceTestCard(oneTestCard, player0, gameState, 2, 2);

        PlaceTestCard(oneTestCard, player1, gameState, 4, 0);
        PlaceTestCard(oneTestCard, player1, gameState, 4, 1);
        PlaceTestCard(oneTestCard, player1, gameState, 4, 2);

        //PlaceTestCard(oneTestCard, player1, gameState, 3, 0);
        //PlaceTestCard(oneTestCard, player1, gameState, 3, 1);
        //PlaceTestCard(oneTestCard, player1, gameState, 3, 2);
    }

    private void PlaceTestCard(CardData cardData, CardPlayer player, GameState gameState, int x, int y)
    {
        var card = new Card(cardData, player);
        player.Hand.AddCard(card);
        var moves = player.Hand.GetCardPlayMoves(gameState);
        if(moves == null || moves.Count == 0)
        {
            return;
        }
        var move = moves[^1];
        var choiseHandler = new RandomChoiceHandler();
        move.Execute(choiseHandler);
    }

    private void PopulateDeck(CardPlayer player0, CardPlayer player1, DeckData deck)
    {
        //PopulateDeck(player0, player1);
        //return;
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
            var cardData = oneTestCard;
            //var cardData = GetRandomCardData();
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
        var cards = cardDatabase.Cards;
        var cardData = cards[Random.Range(0, cards.Count)];
        return cardData;
    }

    private IEnumerator PlaySequenceStepInput(GameState gameState, IChoiceHandler choiceHandlerPlayer0, IChoiceHandler choiceHandlerPlayer1)
    {
        while (true)
        {
            while(!Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                yield return null;
            }

            gameVisual.Display(gameState);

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

                while (!Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    yield return null;
                }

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

    private IEnumerator PlayMultipleGames()
    {
        var fullExecution = System.Diagnostics.Stopwatch.StartNew();
        var wins = 0;
        var draws = 0;

        var imperfectionHelper = new ImperfectionHelper(cardDatabase);

        for (int i = 0; i < testIterations; i++)
        {
            //Init
            var players = new List<CardPlayer>();

            var player0 = new CardPlayer("Player 0", Color.blue, false, 0);
            players.Add(player0);
            var player1 = new CardPlayer("Player 1", Color.red, true, 1);
            players.Add(player1);

            //PopulateDeck(player0, player1, testDecks[0]);
            PopulateDeck(player0);
            PopulateDeck(player1);

            var boardState = new BoardState(3, 5);
            boardState.SetDefaultInfluences(player0, player1);
            var gameState = new GameState(boardState, players);
            //PrepareTestBoardState(player0, player1, gameState);
            gameState.onGameEnded += OnGameEnded;
            gameVisual.Display(gameState);

            var mctsChoiceHandler = new MctsChoiceHandler(imperfectionHelper, probabilityCheckMoveIterations);
            var randomChoiceHandler = new RandomChoiceHandler();

            var gameWatch = System.Diagnostics.Stopwatch.StartNew();
            yield return PlaySequence(gameState, mctsChoiceHandler, randomChoiceHandler);
            //yield return PlaySequenceStepInput(gameState, mctsChoiceHandler, randomChoiceHandler);
            gameWatch.Stop();
            if(!gameState.TryGetPlayerWithMostScore(out var winner, out _))
            {
                draws++;
            }
            else if(winner.Index == 0)
            {
                wins++;
            }            
            Debug.Log($"Game [{i}]: execution {gameWatch.ElapsedMilliseconds * 0.001f} ||| w:{wins} d:{draws} l:{i - wins - draws + 1}");
        }
        Debug.Log($"Full exection of [{wins}/{testIterations}] ({(((float)wins)/ testIterations).ToString("P1")}) [{draws}]: takes {fullExecution.ElapsedMilliseconds * 0.001f}");
    }


    private IEnumerator PlaySequence(GameState gameState, IChoiceHandler choiceHandlerPlayer0, IChoiceHandler choiceHandlerPlayer1)
    {
        while (true)
        {
            gameVisual.Display(gameState);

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
