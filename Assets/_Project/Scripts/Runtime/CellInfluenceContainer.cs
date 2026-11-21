public class CellInfluenceContainer
{
    private int _leaderPlayerIndex;
    private int _currentInfluence;

    public int LeaderPlayerIndex => _leaderPlayerIndex;
    public int CurrentInfluence => _currentInfluence;

    public CellInfluenceContainer()
    {
        _leaderPlayerIndex = -1;
    }

    public CellInfluenceContainer(CellInfluenceContainer cloneTarget, CloneContainer cloneContainer)
    {
        _leaderPlayerIndex = cloneTarget.LeaderPlayerIndex;
        _currentInfluence = cloneTarget.CurrentInfluence;
    }

    public void SetInfluence(CardPlayer player, int amount)
    {
        _leaderPlayerIndex = player.Index;
        _currentInfluence = amount;
    }

    public void ProceedCapture(CardPlayer player)
    {
        //Unclaimed or the same
        if(_leaderPlayerIndex < 0 || _leaderPlayerIndex == player.Index)
        {
            _currentInfluence++;
        }
        _leaderPlayerIndex = player.Index;
    }
}
