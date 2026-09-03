using UnityEngine;

public class GameCommand_PlayCard : GameCommand
{
    private Card _card;

    public GameCommand_PlayCard(Card card)
    {
        _card = card;
    }

    public override void Execute()
    {
        var owner = _card.Owner;
        var hand = owner.Hand;

        _card.Pla
        hand.RemoveCard(_card);
    }
}
