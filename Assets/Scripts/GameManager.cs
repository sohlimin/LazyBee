using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public EndScreen endScreen;

    // References to the UI Texts
    public Text minesClearedText;
    public Text availClicksText;

    // Reference to Game
    Game game;

    private bool gameWon = false;
    private bool gameLost = false;

    void Start()
    {
        // Finding the Game Object
        game = FindObjectOfType<Game>();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool hasWon()
    {
        return gameWon;
    }

    public bool hasLost()
    {
        return gameLost;
    }

    public int GetScore()
    {
        return game.GetTimesClicked();
    }

    void CheckInput()
    {
        if (Input.GetKey("r"))
        {
            // copy-pasted restarting the current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private int CalculateScore()
    {
        int score = 108 - game.GetTimesClicked();
        return (int) (score / 68) * 100;
    }

    // Update is called once per frame
    void Update()
    {
        CheckInput();

        // Set the Mines Cleared Text
        minesClearedText.text = game.GetMinesCleared() + " / " + game.GetTotalMines();
        
        //availClicksText.text = "Avail: " +game.GetAvailClicks();
        // Only updating Times Clicked if the Game isn't Won
        if (gameWon == false)
        {
            availClicksText.text = "Motivation: " + game.GetAvailClicks();
        }

        // Winning the Game
        if (game.GetMinesCleared() == game.GetTotalMines() && !gameLost)
        {
            gameWon = true;
            endScreen.ShowWinScreen(CalculateScore());
        }

        if (game.GetAvailClicks() == 0 && !gameWon)
        {
            gameLost = true;
            endScreen.ShowLostScreen();
        }
    }
}
