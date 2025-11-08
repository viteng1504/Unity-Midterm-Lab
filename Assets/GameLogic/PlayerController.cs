using UnityEngine;

public class PlayerController : MonoBehaviour
{
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Star"))
        {
            GameManager.Instance.AddScore(10); // +10 điểm
            Destroy(other.gameObject);
        }
    }
}
