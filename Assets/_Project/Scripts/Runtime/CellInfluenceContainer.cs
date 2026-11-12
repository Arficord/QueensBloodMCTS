public class CellInfluenceContainer
{
    private int _leaderPlayerIndex;
    private int _currentInfluence;

    public int LeaderPlayerIndex => _leaderPlayerIndex;
    public int CurrentInfluence => _currentInfluence;

    public CellInfluenceContainer()
    {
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
        if(_leaderPlayerIndex == player.Index)
        {
            _currentInfluence++;
            return;
        }
        _leaderPlayerIndex = player.Index;
    }
}
