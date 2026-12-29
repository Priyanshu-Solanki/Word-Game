using System.Collections.Generic;

[System.Serializable]
public class GridData
{
    public int tileType;
    public string letter;
}

[System.Serializable]
public class GameData
{
    public int bugCount;
    public int wordCount;
    public int timeSec;
    public int totalScore;
    public GridSize gridSize;
    public List<GridData> gridData;
}

[System.Serializable]
public class GridSize
{
    public int x;
    public int y;
}

[System.Serializable]
public class GameDataContainer
{
    public List<GameData> data;
}