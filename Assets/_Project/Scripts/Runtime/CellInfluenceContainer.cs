using System.Collections.Generic;

public class CellInfluenceContainer
{
    private int[] _influences;

    private int _leaderPlayerIndex;
    private int _leaderInfluence;

    public int LeaderPlayerIndex => _leaderPlayerIndex;
    public int LeaderInfluence => _leaderInfluence;

    public CellInfluenceContainer()
    {
        _influences = new int[2];
    }

    public CellInfluenceContainer(CellInfluenceContainer cloneTarget, CloneContainer cloneContainer)
    {
        var cloneInfluences = cloneTarget._influences;

        _influences = new int[cloneInfluences.Length];
        for (int i = 0; i < cloneInfluences.Length; i++)
        {
            _influences[i] = cloneInfluences[i];
        }

        _leaderPlayerIndex = cloneTarget.LeaderPlayerIndex;
        _leaderInfluence = cloneTarget.LeaderInfluence;
    }

    public void ChangeInfluenceBy(CardPlayer player, int amount)
    {
        _influences[player.Index] += amount;

        TryGetPlayerWithMostInfluence(out _leaderPlayerIndex, out _leaderInfluence);
    }

    private bool TryGetPlayerWithMostInfluence(out int leaderIndex, out int influence)
    {
        leaderIndex = -1;
        var influenceMax = 0; 
        var influenceSum = 0; 
        var influencers = 0;

        for (int i = 0; i < _influences.Length; i++)
        {
            influencers++;
            var itemInfluence = _influences[i];

            influenceSum += itemInfluence;
            if (itemInfluence > influenceMax)
            {
                influenceMax = itemInfluence;
                leaderIndex = i;
            }
        }

        influence = influenceMax;

        if(influencers > 1)
        {
            influence -= influenceSum - influenceMax; //other than max influences
        }

        if(influence == 0)
        {
            leaderIndex = -1;
            return false;
        }

        return true;
    }
}
