using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardDatabase", menuName = "Card Game/Card Database")]
public class CardDatabase : ScriptableObject
{
    [SerializeField] private List<CardData> cards;

    public List<CardData> Cards => cards;
}
