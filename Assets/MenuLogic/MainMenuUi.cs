using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("References")]
    public GameObject instructionPanel;

    public void OnStartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OnInstruction()
    {
        instructionPanel.SetActive(true);
    }

    public void OnCloseInstruction()
    {
        instructionPanel.SetActive(false);
    }

    public void OnExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Dừng trong editor
#else
        Application.Quit(); // Thoát khi build
#endif
    }
}
