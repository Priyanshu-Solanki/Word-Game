using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuScreen : MonoBehaviour
{
    public void QuitBtn()
    {
        Application.Quit();
    }

    public void EndlessModeBtn()
    {
        GameManager.instance.isEndLessMode = true;
        GameManager.instance.gameStarted = true;
        GameManager.instance.NewEndlessGame();
    }
}
