using UnityEngine;
using UnityEngine.SceneManagement;

public class gameloop : MonoBehaviour
{
    public GameObject gameOverPanel;  // ← LOSER
    public GameObject winPanel;       // ← WINNER
    public SoundHandler soundHandler;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false); //  LOSER
        winPanel.SetActive(false);      // WINNER
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("gameover"))
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
            soundHandler.Sound("lose");
        }

        if (other.CompareTag("win"))
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f;
            soundHandler.Sound("win");
        }
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;//y3awedd 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
