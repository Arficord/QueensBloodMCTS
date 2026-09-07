using System.Collections.Generic;

public class CardPlayerHand
{
    private List<Card> _cards = new List<Card>();

    public CardPlayerHand()
    {
    }

    public CardPlayerHand(CardPlayerHand copyTarget)
    {
        _cards = new List<Card>();

        var cards = copyTarget.Cards;
        for (int i = 0; i < cards.Count; i++)
        {
            _cards.Add(new Card(cards[i]));
        }
    }

    public List<Card> Cards => _cards;

    public void AddCard(Card card)
    {
        _cards.Add(card);
    }

    public void RemoveCard(Card card)
    {
        _cards.Remove(card);
    }

    public List<GameCommand> GetCardPlayMoves(GameState gameState)
    {
        var playableCards = GetPlayableCards(gameState);
        var moves = new List<GameCommand>();
        for (int i = 0; i < playableCards.Count; i++)
        {
            var card = playableCards[i];
            moves.Add(new GameCommand_PlayCard(card, gameState));
        }

        return moves;
    }

    public List<Card> GetPlayableCards(GameState gameState)
    {
        var playableCards = new List<Card>();

        for (int i = 0; i < _cards.Count; i++)
        {
            var card = _cards[i];
            var awailableCardMoves = card.GetAwailablePlayMoves(card, gameState);

            if (awailableCardMoves != null && awailableCardMoves.Count != 0)
            {
                playableCards.Add(card);
            }
        }

        return playableCards;
    }
}
