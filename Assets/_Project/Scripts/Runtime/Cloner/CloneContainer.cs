using System.Collections.Generic;

public class CloneContainer
{
    private Dictionary<CardPlayer, CardPlayer> originalToClonePair = new();

    public CardPlayer GetCloneForOriginal(CardPlayer clone)
    {
        if(clone == null)
        {
            return null;
        }

        return originalToClonePair[clone];
    }

    public void SetCloneForOriginal(CardPlayer original, CardPlayer clone)
    {
        originalToClonePair[original] = clone;
    }
}
