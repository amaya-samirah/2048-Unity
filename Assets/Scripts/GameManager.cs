using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public TileBoard board;
    public CanvasGroup gameOver;
    public CanvasGroup gameWin;
    public CanvasGroup gameStateOptions;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public int gameState;

    private int score;

    private void Start()
    {
        NewGame();
    }

    // Player clicks a button that decides the game state (i.e. 512, 1026, 2048)
    public void State256() { ChooseGameState(256); }
    public void State512() { ChooseGameState(512); }
    public void State1024() { ChooseGameState(1024); }
    public void State2048() { ChooseGameState(2048); }

    private void ChooseGameState(int gameState)
    {
        this.gameState = gameState;
        gameStateOptions.alpha = 0f;
        gameStateOptions.interactable = false;
        gameStateOptions.blocksRaycasts = false;
        board.enabled = true;
    }

    public void NewGame()
    {
        SelectState();
        
        // Reset
        SetScore(0);
        highScoreText.text = LoadHighScore().ToString();

        // Get rid of screen
        gameOver.alpha = 0f;
        gameOver.interactable = false;
        gameOver.blocksRaycasts = false;

        gameWin.alpha = 0f;
        gameWin.interactable = false;
        gameWin.blocksRaycasts = false;

        board.ClearBoard();
        board.CreateTile();
        board.CreateTile();
        board.enabled = true;  // enable user inputs
    }

    private void SelectState()
    {
        board.enabled = false;
        gameStateOptions.interactable = true;
        gameStateOptions.blocksRaycasts = true;
        gameStateOptions.alpha = 1f;
    }

    public void GameOver()
    {
        board.enabled = false;
        gameOver.interactable = true;
        gameOver.blocksRaycasts = false;
        StartCoroutine(Fade(gameOver, 1f, 1f));
    }

    public void GameWin()
    {
        board.enable = false;
        gameWin.interactable = true;
        gameWin.blocksRaycasts = true;
        StartCoroutine(Fade(gameWin, 1f, 1f));
    }

    // Fade game over screen in/out
    private IEnumerator Fade(CanvasGroup canvasGroup, float to, float delay)
    {
        yield return new WaitForSeconds(delay);

        float elapsedTime = 0f;
        float duration = 0.5f;
        float from = canvasGroup.alpha;

        while (elapsedTime < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = to;
    }

    // Score increases when tiles merge together
    public void IncreaseScore(int points)
    {
        SetScore(score + points);
    }

    // Set current score
    private void SetScore(int score)
    {
        this.score = score;
        scoreText.text = score.ToString();

        SaveHighScore();
    }

    // Save high score
    private void SaveHighScore()
    {
        // load score
        int highScore = LoadHighScore();
        if (score > highScore)
        {
            PlayerPrefs.SetInt("highscore", score);
        }
    }

    // Load in saved high score
    private int LoadHighScore()
    {
        return PlayerPrefs.GetInt("highscore", 0);
    }
}
