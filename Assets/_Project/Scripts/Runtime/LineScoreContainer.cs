using System.Collections.Generic;

public class LineScoreContainer
{
    private int[] _scores;

    public LineScoreContainer()
    {
        _scores = new int[2];
    }

    public LineScoreContainer(LineScoreContainer scoreContainer, CloneContainer cloneContainer)
    {
        var copyScores = scoreContainer._scores;
        _scores = new int[copyScores.Length];

        for (int i = 0; i < scoreContainer._scores.Length; i++)
        {
            int copyScore = scoreContainer._scores[i];
            var clonePlayer = cloneContainer.GetClonePlayer(i);
            _scores[clonePlayer.Index] = copyScore;
        }
    }

    public int GetPlayerScore(CardPlayer player)
    {
        return _scores[player.Index];
    }

    public void ChangeScoreBy(CardPlayer player, int amount)
    {
        _scores[player.Index] += amount;
    }

    public bool GetPlayerWithMostScore(out int playerId, out int score)
    {
        playerId = -1;
        var scoreMax = 0;
        var multipleMaxScores = false;

        for (int i = 0; i < _scores.Length; i++)
        {
            var itemScore = _scores[i];

            if(itemScore == scoreMax)
            {
                multipleMaxScores = true;
                continue;
            }

            if (itemScore > scoreMax)
            {
                scoreMax = itemScore;
                playerId = i;
                multipleMaxScores = false;
            }
        }

        score = scoreMax;

        if(multipleMaxScores)
        {
            return false;
        }

        return playerId != -1;
    }
}
