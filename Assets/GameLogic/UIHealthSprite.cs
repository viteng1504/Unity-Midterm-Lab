using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIHealthDisplay : MonoBehaviour
{
    [Header("References")]
    public OnDamaged playerHealth; 
    public Image heartIcon;         
    public Text healthText; 

    void Update()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<OnDamaged>();
            }
        }

        if (playerHealth != null)
        {
            int currentHealth = playerHealth.health;

            healthText.text = "Health: x" + currentHealth;

            if (currentHealth <= 0)
            {
                if (SceneManager.GetActiveScene().name != "GameOverScene")
                {
                    SceneManager.LoadScene("GameOverScene");
                }
            }
        }
        else
        {
            healthText.text = "Health: x0";
        }
    }
}
