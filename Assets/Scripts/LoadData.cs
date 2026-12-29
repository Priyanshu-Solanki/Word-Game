using UnityEngine;
using System.Collections.Generic;

public class LoadData : MonoBehaviour
{
    public GameDataContainer gameDataContainer;

    void Start()
    {

        TextAsset jsonFile = Resources.Load<TextAsset>("levelData");

        if (jsonFile != null)
        {
            gameDataContainer = JsonUtility.FromJson<GameDataContainer>(jsonFile.text);
        }
        else
        {
            Debug.LogError("JSON file not found!");
        }
    }
}
