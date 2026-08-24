using UnityEngine;


[CreateAssetMenu(fileName = "FactionData", menuName = "Card Game/Faction Data")]
public class FactionData : ScriptableObject
{
    [SerializeField] private string title;
    [SerializeField] private Color factionColor;

    public Color FactionColor => factionColor;
}
