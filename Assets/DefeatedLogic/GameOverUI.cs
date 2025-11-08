using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public Text scoreText;

    void Start()
    {
        // Lấy điểm từ GameManager
        if (GameManager.Instance != null)
        {
            scoreText.text = "Score: " + GameManager.Instance.score;
        }
    }

    public void OnRetryButton()
    {
        // Reload lại scene hiện tại (chơi lại)
        SceneManager.LoadScene("GameScene");

    }

    public void OnMenuButton()
    {
        // Quay về menu chính
        SceneManager.LoadScene("MainMenuScene");
    }
}
