using UnityEngine;

public class OnDamaged : MonoBehaviour
{
    public int health = 1;
    public float invulnPeriod = 0;
    float invulnTimer = 0;
    int correctLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        correctLayer = gameObject.layer;    
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(gameObject.CompareTag("Player") && collision.CompareTag("Star"))
        {
            GameManager.Instance.AddScore(10); // +10 điểm
            Destroy(collision.gameObject);     // xoá ngôi sao
        }
        else
        {

            health--;
        }
        invulnTimer = invulnPeriod;
        //gameObject.layer = 10;
        if (collision.CompareTag("Enemy"))
        {
            // tăng điểm
            GameManager.Instance.AddScore(50); // +50 điểm khi bắn trúng enemy

        }

    }

    // Update is called once per frame
    void Update()
    {
        invulnTimer -= Time.deltaTime;

        if(invulnTimer <= 0 )
        {
            gameObject.layer = correctLayer;
        }

        if(health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
