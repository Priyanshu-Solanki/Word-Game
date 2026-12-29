using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadWordList : MonoBehaviour
{
    public List<string> words = new List<string>();
    public TextAsset wordListFile; // Drag your wordList.txt here in the Inspector

    void Start()
    {
        if (wordListFile != null)
        {
            string fileContent = wordListFile.text;
            ProcessWordList(fileContent);
        }
        else
        {
            Debug.LogError("TextAsset (wordListFile) not assigned or missing!");
        }
    }

    private void ProcessWordList(string fileContent)
    {
        string[] lines = fileContent.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines)
        {
            string trimmedWord = line.Trim();
            if (!string.IsNullOrEmpty(trimmedWord))
            {
                words.Add(trimmedWord);
            }
        }

        Debug.Log($"Loaded {words.Count} words successfully.");
    }
}

