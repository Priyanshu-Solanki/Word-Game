using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelIconButton : MonoBehaviour
{
    public int level;

    private void Start()
    {
        GetComponentInChildren<TextMeshProUGUI>().text = level.ToString();
    }

    public void NewGame()
    {
        GameManager.instance.gameCanvas.SetActive(true);
        GameManager.instance.levelCanvas.SetActive(false);
        GameManager.instance.gameStarted = true;
        GameManager.instance.NewGame(level);
    }
}
