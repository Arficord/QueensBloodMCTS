using System.Collections.Generic;
using UnityEngine;

public class LineScoreContainer : MonoBehaviour
{
    private Dictionary<CardPlayer, int> _scores = new Dictionary<CardPlayer, int>();

    public LineScoreContainer()
    {
    }

    public LineScoreContainer(LineScoreContainer scoreContainer, CloneContainer cloneContainer)
    {
        foreach (var scoreCopyPair in scoreContainer._scores)
        {
            var clonePlayer = cloneContainer.GetCloneForOriginal(scoreCopyPair.Key);
            _scores[clonePlayer] = scoreCopyPair.Value;
        }
    }

    public int GetPlayerScore(CardPlayer player)
    {
        if (_scores.TryGetValue(player, out int score))
        {
            return score;
        }
        return 0;
    }

    public void ChangeScoreBy(CardPlayer player, int amount)
    {
        if (!_scores.TryGetValue(player, out int currentInfluence))
        {
            currentInfluence = 0;
        }

        _scores[player] = currentInfluence + amount;
    }

    public bool GetPlayerWithMostScore(out CardPlayer player, out int score)
    {
        player = null;
        var scoreMax = 0;
        var multipleMaxScores = false;

        foreach (var item in _scores)
        {
            var itemScore = item.Value;
            var itemPlayer = item.Key;

            if(itemScore == scoreMax)
            {
                multipleMaxScores = true;
                continue;
            }

            if (itemScore > scoreMax)
            {
                scoreMax = itemScore;
                player = itemPlayer;
                multipleMaxScores = false;
            }
        }

        if(multipleMaxScores)
        {
            player = null;
        }

        score = scoreMax;
        return player != null;
    }
}
