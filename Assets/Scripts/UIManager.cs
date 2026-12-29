using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI avgScoreText;
    public TextMeshProUGUI wordsRemText;
    public TextMeshProUGUI timeText;

    public TextMeshProUGUI preGameInfoText;

    public GameObject avgScore;
    public GameObject wordsRem;
    public GameObject timeContainer;
    public GameObject gameOverContainer;


    public void updateScoreText()
    {
        scoreText.text = GameManager.instance.score.ToString();
        DecrementWordsRemaining();
    }

    public void updateAvgScoreText()
    {
        double avg = Math.Round((double)GameManager.instance.score / GameManager.instance.foundWords.Count, 2);
        avgScoreText.text = avg.ToString();
    }

    public void updateFeedbackMessage(int val)
    {
        if(val == 0)
        {
            feedbackText.text = GameManager.instance.currentWord;
        }
        else if(val == 1)
        {
            feedbackText.text = "Invalid Word";
        }
        else
        {
            feedbackText.text = "Already Found";
        }
    }

    public void updatePreGameInfoText(int words, int time, int score)
    {
        if(words != 0)
        {
            preGameInfoText.text += "Make " + words + " words";

            if(score != 0)
            {
                preGameInfoText.text += " & ";
            }
            else if(time != 0)
            {
                preGameInfoText.text += " in ";
            }

            avgScore.SetActive(false);
            wordsRem.SetActive(true);

            wordsRemText.text = words.ToString();
        }

        if(score != 0)
        {
            preGameInfoText.text += "Reach " + score + " score";

            if(time!=0)
                preGameInfoText.text += " in ";
        }
        
        if(time !=0)
        {
            preGameInfoText.text += time + "seconds";
            timeContainer.SetActive(true);

            timeText.text = time.ToString();
            InvokeRepeating("DecrementTime", 0f, 1f);
        }
    }

    private void DecrementTime()
    {
        int remainingTime = int.Parse(timeText.text);

        // Decrement the time
        remainingTime--;

        // Update the timeText to show the new value
        timeText.text = remainingTime.ToString();

        // If time reaches zero, stop the timer and trigger end game logic
        if (remainingTime <= 0)
        {
            CancelInvoke("DecrementTime");
            //HandleGameOver();
        }
    }

    private void HandleGameOver()
    {
        if(!GameManager.instance.isEndLessMode)
        {
            gameOverContainer.SetActive(true);
            preGameInfoText.text = "";
        }      
    }

    public void DecrementWordsRemaining()
    {
        int remainingWords = int.Parse(wordsRemText.text);

        remainingWords--;

        wordsRemText.text = remainingWords.ToString();

        if (remainingWords <= 0)
        {
            HandleGameOver();
        }
    }
    public void BackButton()
    {
        GameManager.instance.gameStarted = false;
        GameManager.instance.isEndLessMode = false;
        GameManager.instance.ClearBoard();

        preGameInfoText.text = "";

        avgScore.SetActive(true);
        wordsRem.SetActive(false);
        timeContainer.SetActive(false);
        gameOverContainer.SetActive(false);
    }

    public void PlayAgainButton()
    {
        GameManager.instance.NewGame(GameManager.instance.level);
    }

    public void NextLevelButton()
    {
        GameManager.instance.NewGame(GameManager.instance.level + 1);
    }
}
