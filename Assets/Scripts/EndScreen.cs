using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
    public GameObject EndScreenUI;
    public Text ScoreText;
    public Text StatusText;

    public void ShowWinScreen(int score)
    {
        EndScreenUI.SetActive(true);
        StatusText.text = "You Win!";
        DisplayScore(score);
    }

    public void ShowLostScreen()
    {
        EndScreenUI.SetActive(true);
        StatusText.text = "You Lost.";
        ScoreText.text = "You were too tired to collect the pollen. The Queen will not give you anything.";
    }

    private void DisplayScore(int score)
    {
        ScoreText.text = "      Score: " + score;
        ScoreText.fontSize = 55;
    }
}
