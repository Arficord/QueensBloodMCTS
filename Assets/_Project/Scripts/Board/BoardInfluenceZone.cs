using System;
using UnityEngine;

// NOTE: Unity's serializer cannot serialize multidimensional arrays (bool[,]) directly —
// a field like [SerializeField] private bool[,] influenceMap; will always come back empty
// after a domain reload, entering/exiting play mode, or a build. To make the inspector
// below actually persist data, this version stores the grid as a flat bool[] plus a
// width/height, and rebuilds the bool[,] view via ISerializationCallbackReceiver.
[Serializable]
public class BoardInfluenceZone : ISerializationCallbackReceiver
{
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private bool[] flatMap = new bool[0];

    private bool[,] influenceMap;
    public bool[,] InfluenceMap => influenceMap;

    public int Width => width;
    public int Height => height;

    public void Resize(int newWidth, int newHeight)
    {
        newWidth = Mathf.Max(0, newWidth);
        newHeight = Mathf.Max(0, newHeight);

        bool[,] newMap = new bool[newWidth, newHeight];
        if (influenceMap != null)
        {
            int copyWidth = Mathf.Min(newWidth, influenceMap.GetLength(0));
            int copyHeight = Mathf.Min(newHeight, influenceMap.GetLength(1));
            for (int x = 0; x < copyWidth; x++)
                for (int y = 0; y < copyHeight; y++)
                    newMap[x, y] = influenceMap[x, y];
        }

        influenceMap = newMap;
        width = newWidth;
        height = newHeight;
        FlattenToSerializedArray();
    }

    public bool GetInfluenceAtCentralPosition(int x, int y)
    {
        return GetInfluenceAtPosition(x + width/2, y + height/2);
    }

    public bool GetInfluenceAtPosition(int x, int y)
    {
        if(x < 0 || x >= width || y < 0 || y >= height)
        {
            return false;
        }

        return influenceMap[x, y];
    }

    public BoardInfluenceZone GetMirroredZoneHorizontal()
    {
        var mirrored = new BoardInfluenceZone();
        mirrored.Resize(width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                mirrored.influenceMap[x, y] = influenceMap[width - 1 - x, y];
            }
        }

        mirrored.FlattenToSerializedArray();
        return mirrored;
    }

    #region Serialization
    public void OnBeforeSerialize()
    {
        FlattenToSerializedArray();
    }

    public void OnAfterDeserialize()
    {
        influenceMap = new bool[width, height];
        if (flatMap == null) return;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int i = x + y * width;
                if (i < flatMap.Length)
                    influenceMap[x, y] = flatMap[i];
            }
        }
    }

    private void FlattenToSerializedArray()
    {
        if (influenceMap == null)
        {
            flatMap = new bool[0];
            return;
        }

        width = influenceMap.GetLength(0);
        height = influenceMap.GetLength(1);
        flatMap = new bool[width * height];

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                flatMap[x + y * width] = influenceMap[x, y];
    }
    #endregion
}