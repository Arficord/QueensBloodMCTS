using UnityEngine;

public class BoardVisual : MonoBehaviour
{
    [SerializeField] private LineVisual[] lineVisual;

    public void DisplayState(BoardState state, GameState gameState)
    {
        var stateLines = state.Lines;
        for (int i = 0; i < stateLines.Length; i++)
        {
            lineVisual[i].Display(stateLines[i], gameState);
        }
    }
}
