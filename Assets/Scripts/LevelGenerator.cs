using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class BoggleLevelGenerator : MonoBehaviour
{
    public int gridX = 4; // Grid width
    public int gridY = 4; // Grid height
    public int wordCount = 5; // Number of words to include
    public List<string> wordList = new List<string>(); // List of words to use
    private char[,] grid;

    private void Start()
    {
        grid = new char[gridX, gridY]; // Initialize grid
        InitializeGrid();

        wordList = GetComponent<LoadWordList>().words;
    }

    public void GenerateLevel()
    {
        // Clear the grid and populate with words
        InitializeGrid();
        List<string> placedWords = PlaceWordsInGrid();

        // Fill empty spaces with random letters
        FillEmptySpaces();

        // Save the grid to a file
        SaveGridToFile(placedWords);
    }

    private void InitializeGrid()
    {
        for (int x = 0; x < gridX; x++)
        {
            for (int y = 0; y < gridY; y++)
            {
                grid[x, y] = '\0'; // Empty character
            }
        }
    }

    private List<string> PlaceWordsInGrid()
    {
        List<string> placedWords = new List<string>();
        List<string> validWords = wordList.Where(w => w.Length <= Mathf.Max(gridX, gridY)).OrderBy(_ => Random.value).ToList();

        foreach (string word in validWords)
        {
            if (placedWords.Count >= wordCount)
                break;

            if (TryPlaceWord(word))
            {
                placedWords.Add(word);
                Debug.Log($"Placed Word: {word}");
            }
        }

        if (placedWords.Count < wordCount)
        {
            Debug.LogWarning("Not enough words could be placed in the grid.");
        }

        return placedWords;
    }

    private bool TryPlaceWord(string word)
    {
        int maxAttempts = 100;

        while (maxAttempts-- > 0)
        {
            // Pick a random starting position
            int startX = Random.Range(0, gridX);
            int startY = Random.Range(0, gridY);

            // Pick a random direction
            (int dx, int dy)[] directions = new (int, int)[]
            {
                (1, 0), (0, 1), (1, 1), (-1, 0), (0, -1), (-1, -1), (1, -1), (-1, 1) // All 8 directions
            };

            var shuffledDirections = directions.OrderBy(_ => Random.value).ToList();

            foreach ((int dx, int dy) direction in shuffledDirections)
            {
                if (CanPlaceWord(word, startX, startY, direction.dx, direction.dy))
                {
                    PlaceWord(word, startX, startY, direction.dx, direction.dy);
                    return true;
                }
            }
        }

        return false;
    }

    private bool CanPlaceWord(string word, int startX, int startY, int dx, int dy)
    {
        int x = startX, y = startY;

        foreach (char letter in word)
        {
            if (x < 0 || x >= gridX || y < 0 || y >= gridY)
                return false; // Out of bounds

            if (grid[x, y] != '\0' && grid[x, y] != letter)
                return false; // Collision with another word

            x += dx;
            y += dy;
        }

        return true;
    }

    private void PlaceWord(string word, int startX, int startY, int dx, int dy)
    {
        int x = startX, y = startY;

        foreach (char letter in word)
        {
            grid[x, y] = letter;
            x += dx;
            y += dy;
        }
    }

    private void FillEmptySpaces()
    {
        for (int x = 0; x < gridX; x++)
        {
            for (int y = 0; y < gridY; y++)
            {
                if (grid[x, y] == '\0')
                {
                    grid[x, y] = (char)Random.Range(65, 91); // Random uppercase letter
                }
            }
        }
    }

    private void SaveGridToFile(List<string> placedWords)
    {
        string filePath = Path.Combine(Application.dataPath, "BoggleLevel.json");

        // Convert grid to a serialized format
        List<LevelTile> gridData = new List<LevelTile>();
        for (int x = 0; x < gridX; x++)
        {
            for (int y = 0; y < gridY; y++)
            {
                gridData.Add(new LevelTile
                {
                    tileType = 0,
                    letter = grid[x, y].ToString().ToUpper()
                });
            }
        }

        LevelData levelData = new LevelData
        {
            bugCount = 0,
            wordCount = placedWords.Count,
            timeSec = 0,
            totalScore = 0,
            gridSize = new LevelGridSize { x = gridX, y = gridY },
            gridData = gridData
        };

        // Serialize to JSON and save
        string jsonData = JsonUtility.ToJson(levelData, true);
        File.WriteAllText(filePath, jsonData);

        Debug.Log($"Level saved with {placedWords.Count} words to: {filePath}");
    }
}

[System.Serializable]
public class LevelTile
{
    public int tileType;
    public string letter;
}

[System.Serializable]
public class LevelGridSize
{
    public int x;
    public int y;
}

[System.Serializable]
public class LevelData
{
    public int bugCount;
    public int wordCount;
    public int timeSec;
    public int totalScore;
    public LevelGridSize gridSize;
    public List<LevelTile> gridData;
}
