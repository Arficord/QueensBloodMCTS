using System.Collections.Generic;

public class CloneContainer
{
    private Dictionary<CardPlayer, CardPlayer> originalToClonePair = new();

    public CardPlayer GetCloneForOriginal(CardPlayer clone)
    {
        return originalToClonePair[clone];
    }

    public void SetCloneForOriginal(CardPlayer original, CardPlayer clone)
    {
        originalToClonePair[original] = clone;
    }
}
