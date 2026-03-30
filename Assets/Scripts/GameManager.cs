using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TextMeshProUGUI ScoreText;
    [SerializeField] private GameObject gameOverUi;
    private bool isGameOver = false;
    void Start()
    {
        UpdateScore();
        gameOverUi.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void AddScore(int points)
    {
        if (!isGameOver)
        {
            score += points;
            UpdateScore();
        }
    }
    private void UpdateScore()
    {
        ScoreText.text = score.ToString();
    }
    public void GameOver()
    {
        isGameOver = true;
        score = 0;
        Time.timeScale = 0;
        gameOverUi.SetActive(true);
    }
    public void RestartGame()
    {
        isGameOver = false ;
        score = 0;
        UpdateScore() ;
        Time.timeScale = 1;
        SceneManager.LoadScene("Level 1");
    }
    public bool IsGameOver()
    {
        return isGameOver;
    }
}
