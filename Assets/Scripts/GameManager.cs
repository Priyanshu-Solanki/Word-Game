using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Objects")]
    public GameObject GameBoard;
    public TextMeshProUGUI foundWordsUI;
    public GameObject RowPrefab;
    public GameObject TilePrefab;

    [Header("Canvas")]
    public GameObject gameCanvas;
    public GameObject levelCanvas;

    [Header("Game State")]
    public string currentWord = "";
    public List<GameObject> currentElements = new List<GameObject>();
    public List<string> foundWords = new List<string>();

    public bool hovering = false;
    public int level = 1;
    public int score;
    public bool gameStarted;
    public bool isEndLessMode;

    private List<List<GameObject>> boardTiles = new List<List<GameObject>>();
    private LoadData loadData;
    private LoadWordList loadWordList;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        loadData = GetComponent<LoadData>();
        loadWordList = GetComponent<LoadWordList>();
    }

    private void Start()
    {
        // Initialize board structure
        boardTiles = new List<List<GameObject>>();
    }

    public void NewGame(int lvl)
    {
        level = lvl;
        score = 0;
        isEndLessMode = false;
        ClearBoard();
        CreateGameBoard(loadData.gameDataContainer.data[level - 1].gridSize.x, loadData.gameDataContainer.data[level - 1].gridSize.y);
        currentWord = "";

        GameObject.Find("UIManager").GetComponent<UIManager>()
            .updatePreGameInfoText(loadData.gameDataContainer.data[level-1].wordCount,
            loadData.gameDataContainer.data[level - 1].timeSec,
            loadData.gameDataContainer.data[level - 1].totalScore);
    }

    public void NewEndlessGame()
    {
        score = 0;
        isEndLessMode = true;
        ClearBoard();
        CreateGameBoard(4, 4); // Default 4x4 grid for endless mode
        currentWord = "";
    }

    private void CreateGameBoard(int gridWidth, int gridHeight)
    {
        int elementIndex = 0;

        for (int i = 0; i < gridHeight; i++)
        {
            List<GameObject> rowTiles = new List<GameObject>();
            GameObject row = Instantiate(RowPrefab, GameBoard.transform);

            for (int j = 0; j < gridWidth; j++)
            {
                GameObject tile = Instantiate(TilePrefab, row.transform);
                Tile tileComponent = tile.GetComponent<Tile>();
                tileComponent.x = i;
                tileComponent.y = j;

                // Assign letters to the tiles
                string letter = isEndLessMode
                    ? GetRandomLetter().ToString()
                    : loadData.gameDataContainer.data[level - 1].gridData[elementIndex++].letter;

                tile.GetComponentInChildren<TextMeshProUGUI>().text = letter;

                rowTiles.Add(tile);
            }

            boardTiles.Add(rowTiles);
        }
    }

    public void ClearBoard()
    {
        foreach (Transform row in GameBoard.transform)
        {
            Destroy(row.gameObject);
        }

        boardTiles.Clear();
        foundWords.Clear();
        score = 0;
        UpdateScore(0);
        foundWordsUI.text = "";
    }

    private char GetRandomLetter()
    {
        return (char)UnityEngine.Random.Range(65, 91); // Random uppercase letter
    }

    private void Update()
    {
        if ((Input.GetMouseButtonUp(0) || Input.touchCount > 1) && gameStarted)
        {
            hovering = false;
            CheckCurrentWord();
            ClearCurrentSelection();
        }
    }

    private void CheckCurrentWord()
    {
        if (GetComponent<LoadWordList>().words.Contains(currentWord.ToLower()))
        {
            if (!foundWords.Contains(currentWord))
            {
                foundWords.Add(currentWord);
                foundWordsUI.text = string.Join(", ", foundWords);
                UpdateScore(currentWord.Length);

                if (isEndLessMode)
                {
                    HandleEndlessModeWordClear();
                }
            }
            else
            {
                GameObject.Find("UIManager").GetComponent<UIManager>().updateFeedbackMessage(2); // Duplicate word
            }
        }
        else
        {
            GameObject.Find("UIManager").GetComponent<UIManager>().updateFeedbackMessage(1); // Invalid word
        }
    }

    private void HandleEndlessModeWordClear()
    {
        currentElements.Sort((a, b) =>  a.GetComponent<Tile>().x.CompareTo(b.GetComponent<Tile>().x));
        foreach (GameObject tile in currentElements)
        {
            int x = tile.GetComponent<Tile>().x;
            int y = tile.GetComponent<Tile>().y;

            for (int i = x; i >= 0; i--)
            {
                if (i != 0 && boardTiles[i - 1][y].GetComponentInChildren<TextMeshProUGUI>().text != "-1")
                {
                    boardTiles[i][y].GetComponentInChildren<TextMeshProUGUI>().text =
                        boardTiles[i - 1][y].GetComponentInChildren<TextMeshProUGUI>().text;
                    boardTiles[i - 1][y].GetComponentInChildren<TextMeshProUGUI>().text = "-1";
                }
                else
                {
                    boardTiles[i][y].GetComponentInChildren<TextMeshProUGUI>().text = "-1";
                }
            }
        }

        // Fill empty tiles with random letters
        FillGridWithValidLetters();
    }

    private void FillGridWithValidLetters()
    {
        List<GameObject> replacedTiles = new List<GameObject>();

        // Replace empty tiles (-1) with random letters
        for (int i = 0; i < boardTiles.Count; i++)
        {
            for (int j = 0; j < boardTiles[i].Count; j++)
            {
                var tileText = boardTiles[i][j].GetComponentInChildren<TextMeshProUGUI>();

                if (tileText.text == "-1")
                {
                    char randomLetter = GetRandomLetter();
                    tileText.text = randomLetter.ToString();
                    replacedTiles.Add(boardTiles[i][j]);
                }
            }
        }

        // Validate the grid; adjust replaced tiles if not solvable
        if (!IsGridSolvable())
        {
            AdjustReplacedTilesForSolvability(replacedTiles);
        }
    }

    private void AdjustReplacedTilesForSolvability(List<GameObject> replacedTiles)
    {
        int attempts = 0;

        while (!IsGridSolvable() && attempts < 100) // Safety limit to prevent infinite loop
        {
            foreach (GameObject tile in replacedTiles)
            {
                char newLetter = GetRandomLetter();
                tile.GetComponentInChildren<TextMeshProUGUI>().text = newLetter.ToString();
            }
            attempts++;
        }

        if (attempts >= 100)
        {
            Debug.LogError("Unable to create a solvable grid after multiple attempts!");
        }
    }

    private bool IsGridSolvable()
    {
        List<string> validWords = GetComponent<LoadWordList>().words;

        for (int i = 0; i < boardTiles.Count; i++)
        {
            for (int j = 0; j < boardTiles[i].Count; j++)
            {
                if (FindWordStartingAt(i, j, validWords))
                {
                    return true; // A valid word is found; the grid is solvable
                }
            }
        }

        return false; // No valid words found; the grid is unsolvable
    }

    private bool FindWordStartingAt(int x, int y, List<string> validWords)
    {
        // All 8 possible directions (dx, dy)
        (int dx, int dy)[] directions = new (int, int)[]
        {
        (0, 1),  // Horizontal (Right)
        (1, 0),  // Vertical (Down)
        (1, 1),  // Diagonal (Down-Right)
        (-1, 0), // Vertical (Up)
        (0, -1), // Horizontal (Left)
        (-1, -1),// Diagonal (Up-Left)
        (1, -1), // Diagonal (Down-Left)
        (-1, 1)  // Diagonal (Up-Right)
        };

        foreach (var (dx, dy) in directions)
        {
            string word = "";
            int cx = x, cy = y;

            while (cx >= 0 && cy >= 0 && cx < boardTiles.Count && cy < boardTiles[0].Count)
            {
                word += boardTiles[cx][cy].GetComponentInChildren<TextMeshProUGUI>().text;

                // Check if the current string forms a valid word
                if (validWords.Contains(word.ToLower()))
                    return true;

                // Move in the current direction
                cx += dx;
                cy += dy;
            }
        }

        return false; // No valid word found in any direction
    }

    private void ClearCurrentSelection()
    {
        currentWord = "";
        foreach (GameObject tile in currentElements)
        {
            tile.GetComponent<Image>().color = Color.white;
        }

        currentElements.Clear();
    }

    public void UpdateScore(int points)
    {
        score += points;
        GameObject.Find("UIManager").GetComponent<UIManager>().updateScoreText();
        GameObject.Find("UIManager").GetComponent<UIManager>().updateAvgScoreText();
    }
}
