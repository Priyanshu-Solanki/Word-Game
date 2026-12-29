using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    public int x;
    public int y;
    public void Clicked()
    {
        GameManager.instance.hovering = true;
        if (!GameManager.instance.currentElements.Contains(gameObject) && GameManager.instance.hovering)
        {
            GameManager.instance.currentElements.Add(gameObject);
            GameManager.instance.currentWord += GetComponentInChildren<TextMeshProUGUI>().text;

            gameObject.GetComponent<Image>().color = Color.gray;

            GameObject.Find("UIManager").GetComponent<UIManager>().updateFeedbackMessage(0);
        }
    }
    public void UpdateCurrentWord()
    {
        if(!GameManager.instance.currentElements.Contains(gameObject) && GameManager.instance.hovering)
        {
            GameManager.instance.currentElements.Add(gameObject);
            GameManager.instance.currentWord += GetComponentInChildren<TextMeshProUGUI>().text;

            gameObject.GetComponent<Image>().color = Color.gray;

            GameObject.Find("UIManager").GetComponent<UIManager>().updateFeedbackMessage(0);
        } 
        else if(GameManager.instance.hovering)
        {
            GameManager.instance.hovering = false;
        }
    }
}
