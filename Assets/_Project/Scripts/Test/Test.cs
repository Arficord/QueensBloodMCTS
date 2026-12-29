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
    [SerializeField] private CardDatabase imperfectionateCardDatabase;
    [SerializeField] private int testIterations = 500;
    [SerializeField] private int probabilityCheckMoveIterations = 1000;

    private const int DECK_SIZE = 15;
    private const int HAND_SIZE = 5;
    private Coroutine _playCoroutine;

    private void Awake()
    {
        Application.runInBackground = true;
        //PrepareTestBoardState();
        _playCoroutine = StartCoroutine(PlayMultipleGames());
    }

    private void PrepareTestBoardState()
    {
        var players = new List<CardPlayer>();
        var player0 = new CardPlayer("Player 0", Color.blue, false, 0);
        players.Add(player0);
        var player1 = new CardPlayer("Player 1", Color.red, true, 1);
        players.Add(player1);

        var boardState = new BoardState(3, 5);
        boardState.SetDefaultInfluences(player0, player1);
        var gameState = new GameState(boardState, players);

        var deck = testDecks[0];
        var card_securityOfficer = deck.Cards[0];
        var card_jUnitWeeper = deck.Cards[2];
        var card_queenBee = deck.Cards[4];
        var card_levrikon = deck.Cards[6];
        var card_grasslandsWolf = deck.Cards[8];
        var card_mu = deck.Cards[10];
        var card_elphandunk = deck.Cards[12];
        var card_magicPot = deck.Cards[14];

        //00:29
        PlaceTestCard(card_queenBee, player0, gameState, 0, 0);
        PlaceTestCard(card_securityOfficer, player1, gameState, 4, 1);

        PlaceTestCard(card_queenBee, player0, gameState, 0, 1);
        PlaceTestCard(card_securityOfficer, player1, gameState, 4, 2);

        PlaceTestCard(card_securityOfficer, player0, gameState, 1, 1);
        PlaceTestCard(card_levrikon, player1, gameState, 3, 1);

        PlaceTestCard(card_securityOfficer, player0, gameState, 1, 1);
        PlaceTestCard(card_levrikon, player1, gameState, 3, 1);

        PlaceTestCard(card_levrikon, player0, gameState, 1, 2);
        PlaceTestCard(card_levrikon, player1, gameState, 2, 1);

        //
        PlaceTestCard(card_grasslandsWolf, player0, gameState, 1, 0);
        PlaceTestCard(card_grasslandsWolf, player1, gameState, 3, 0);

        gameVisual.Display(gameState);
    }

    private void PlaceTestCard(CardData cardData, CardPlayer player, GameState gameState, int x, int y)
    {
        var card = new Card(cardData, player);
        var unit = card.Logic as CardLogic_Unit;

        var placement = gameState.BoardState.Lines[y].Cells[x];
        placement.Card = card;
        unit.OnCardPlaced(gameState.BoardState, card, x, y);
    }

    private void PopulateDeck(CardPlayer player0, CardPlayer player1, DeckData deck)
    {
        //PopulateRandomDeck(player0, player1);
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

        player0.Deck.Shuffle();
        player1.Deck.Shuffle();

        for (int i = 0; i < 5; i++)
        {
            player0.TakeCardFromDeck();
            player1.TakeCardFromDeck();
        }
    }

    private void PopulateRandomDeck(CardPlayer player0, CardPlayer player1)
    {
        for (int i = 0; i < DECK_SIZE; i++)
        {
            //var cardData = oneTestCard;
            var cardData = GetRandomCardData();
            var playCard0 = new Card(cardData, player0);
            player0.Deck.AddCard(playCard0);
            var playCard1 = new Card(cardData, player1);
            player1.Deck.AddCard(playCard1);
        }

        player0.Deck.Shuffle();
        player1.Deck.Shuffle();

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

        Debug.Log($"### Game Ended: {player.Title} is a WINNER ###");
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
            var playableCards = currentPlayer.Hand.GetUniqueCardPlayMoves(gameState);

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

        var imperfectionHelper = new ImperfectionHelper(imperfectionateCardDatabase);

        for (int i = 0; i < testIterations; i++)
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
            //PrepareTestBoardState(player0, player1, gameState);
            gameState.onGameEnded += OnGameEnded;
            gameVisual.Display(gameState);

            var mctsChoiceHandler = new MctsChoiceHandler(imperfectionHelper, probabilityCheckMoveIterations);
            var randomChoiceHandler = new RandomChoiceHandler();

            var gameWatch = System.Diagnostics.Stopwatch.StartNew();
            //yield return PlaySequence(gameState, randomChoiceHandler, randomChoiceHandler);
            //yield return PlaySequence(gameState, mctsChoiceHandler, randomChoiceHandler);
            yield return PlaySequence(gameState, randomChoiceHandler, mctsChoiceHandler);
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
            Debug.Log($"Game [{i}]: execution {gameWatch.ElapsedMilliseconds * 0.001f} ||| w:{wins} d:{draws} l:{i - wins - draws + 1} | {((float)wins/(i+1))*100}% ||| {((float)(i - wins - draws + 1) / (i + 1)) * 100}%");
        }
        Debug.Log($"P:[{probabilityCheckMoveIterations}] Full exection of [{wins}/{testIterations}] ({(((float)wins)/ testIterations).ToString("P1")}) [{draws}]: takes {fullExecution.ElapsedMilliseconds * 0.001f}");
    }


    private IEnumerator PlaySequence(GameState gameState, IChoiceHandler choiceHandlerPlayer0, IChoiceHandler choiceHandlerPlayer1)
    {
        while (true)
        {
            gameVisual.Display(gameState);

            var currentPlayer = gameState.TurnPlayer;
            var handler = gameState.TurnPlayerIndex == 0 ? choiceHandlerPlayer0 : choiceHandlerPlayer1;
            var playableCards = currentPlayer.Hand.GetUniqueCardPlayMoves(gameState);

            if (playableCards.Count != 0)
            {
                var moveSelectionTask = handler.SelectMove(playableCards, gameState, currentPlayer);

                yield return new WaitUntil(() => moveSelectionTask.IsCompleted);
                var moveToPlay = moveSelectionTask.Result;
                //Debug.Log($"{currentPlayer.Title}: execution {moveWatch.ElapsedMilliseconds * 0.001}");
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
