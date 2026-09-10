using System.Collections.Generic;

public class CellInfluenceContainer
{
    private Dictionary<CardPlayer, int> _influences = new Dictionary<CardPlayer, int>();

    private CardPlayer _leaderPlayer;
    private int _leaderInfluence;

    public CardPlayer LeaderPlayer => _leaderPlayer;
    public int LeaderInfluence => _leaderInfluence;

    public CellInfluenceContainer()
    {
    }

    public CellInfluenceContainer(CellInfluenceContainer cloneTarget, CloneContainer cloneContainer)
    {
        foreach (var influenceCopyPair in cloneTarget._influences)
        {
            var clonePlayer = cloneContainer.GetCloneForOriginal(influenceCopyPair.Key);
            _influences[clonePlayer] = influenceCopyPair.Value;
        }

        _leaderPlayer = cloneContainer.GetCloneForOriginal(cloneTarget.LeaderPlayer);
        _leaderInfluence = cloneTarget.LeaderInfluence;
    }

    public void ChangeInfluenceBy(CardPlayer player, int amount)
    {
        if (!_influences.TryGetValue(player, out int currentInfluence))
        {
            currentInfluence = 0;
        }

        _influences[player] = currentInfluence + amount;

        TryGetPlayerWithMostInfluence(out _leaderPlayer, out _leaderInfluence);
    }

    private bool TryGetPlayerWithMostInfluence(out CardPlayer player, out int influence)
    {
        player = null;
        var influenceMax = 0; 
        var influenceSum = 0; 
        var influencers = 0;

        foreach (var item in _influences)
        {
            influencers++;
            var itemInfluence = item.Value;
            var itemPlayer = item.Key;

            influenceSum += itemInfluence;
            if (itemInfluence > influenceMax)
            {
                influenceMax = itemInfluence;
                player = itemPlayer;
            }
        }

        influence = influenceMax;

        if(influencers > 1)
        {
            influence -= influenceSum - influenceMax; //other than max influences
        }

        if(influence == 0)
        {
            player = null;
            return false;
        }

        return true;
    }
}
