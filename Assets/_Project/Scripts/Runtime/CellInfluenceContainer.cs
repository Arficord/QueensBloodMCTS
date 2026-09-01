using System.Collections.Generic;

public class CellInfluenceContainer
{
    private Dictionary<CardPlayer, int> _influences = new Dictionary<CardPlayer, int>();

    public void ChangeInfluenceBy(CardPlayer player, int amount)
    {
        if (!_influences.TryGetValue(player, out int currentInfluence))
        {
            currentInfluence = 0;
        }

        _influences[player] = currentInfluence + amount;
    }

    public bool GetPlayerWithMostInfluence(out CardPlayer player, out int influence)
    {
        player = null;
        var influenceMax = 0; 
        var influenceSum = 0; 

        foreach (var item in _influences)
        {
            var itemInfluence = item.Value;
            var itemPlayer = item.Key;

            influenceSum += itemInfluence;
            if (itemInfluence > influenceMax)
            {
                influenceMax = itemInfluence;
                player = itemPlayer;
            }
        }

        influence = influenceSum - influenceMax;

        if(influence == 0)
        {
            player = null;
            return false;
        }

        return true;
    }
}
