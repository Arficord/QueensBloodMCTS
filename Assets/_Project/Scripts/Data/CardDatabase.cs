using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

[CreateAssetMenu(fileName = "CardDatabase", menuName = "Card Game/Card Database")]
public class CardDatabase : ScriptableObject
{
    [SerializeField] private List<CardData> cards;

    public List<CardData> Cards => cards;

    public CardData GetRandomCard(Random random)
    {
        return cards[random.Next(0, cards.Count)];
    }
}
