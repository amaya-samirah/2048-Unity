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

    public void NewGame()
    {
        // Reset
        SetScore(0);
        highScoreText.text = LoadHighScore().ToString();

        // Get rid of screen
        gameOver.alpha = 0f;
        gameOver.interactable = false;

        board.ClearBoard();
        board.CreateTile();
        board.CreateTile();
        board.enabled = true;  // enable user inputs
    }

    public void GameOver()
    {
        board.enabled = false;
        gameOver.interactable = true;
        StartCoroutine(FadeGameOver(gameOver, 1f, 1f));
    }

    // Fade game over screen in/out
    private IEnumerator FadeGameOver(CanvasGroup canvasGroup, float to, float delay)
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
