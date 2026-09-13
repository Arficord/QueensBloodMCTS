using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DeckData", menuName = "Card Game/Deck Data")]
public class DeckData : ScriptableObject
{
    [SerializeField] private string title;
    [SerializeField] private List<CardData> cards;

    public string Title => title;
    public List<CardData> Cards => cards;
}
