using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int score = 0;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverUi;
    [SerializeField] private GameObject gameWinUi;

    private bool isGameOver = false;
    private bool isGameWin = false;

    void Start()
    {
        Time.timeScale = 1;

        gameOverUi.SetActive(false);
        gameWinUi.SetActive(false);

        UpdateScore();
    }

    public void AddScore(int point)
    {
        if (isGameOver || isGameWin) return;

        score += point;
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = score.ToString();
    }

    // ❌ THUA
    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Time.timeScale = 0;

        gameOverUi.SetActive(true);
    }

    // 🔁 PLAY AGAIN (màn hiện tại)
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 🏆 THẮNG
    public void GameWin()
    {
        if (isGameWin) return;

        isGameWin = true;
        Time.timeScale = 0;

        gameWinUi.SetActive(true);
    }

    // 👉 NEXT LEVEL hoặc MENU nếu là màn cuối
    public void Next()
    {
        Time.timeScale = 1;

        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            // màn cuối → về menu
            SceneManager.LoadScene("Menu");
        }
    }

    public void GoMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
    public bool IsGameOver()
    {
        return isGameOver;
    }
    public bool IsGameWin()
    {
        return isGameWin;
    }
}

