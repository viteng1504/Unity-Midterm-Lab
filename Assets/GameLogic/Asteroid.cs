using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed = 1f;
    public Vector2 direction = Vector2.down;
    public GameObject explosionPrefab; // hiệu ứng nổ
    public AudioClip explosionSound;
    public float explosionDuration = 1f; // thời gian tồn tại của hiệu ứng nổ

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        // destroy if out of screen
        if (Mathf.Abs(transform.position.y) > 3f || Mathf.Abs(transform.position.x) > 3f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           

            Explode(); // hiệu ứng nổ
            Destroy(gameObject);
        }

        if (other.CompareTag("PlayerBullet"))
        {
            GameManager.Instance.AddScore(20);
            Destroy(other.gameObject);
            Explode(); // hiệu ứng nổ
            Destroy(gameObject);
        }
    }

    void Explode()
    {
        if (explosionPrefab != null)
        {
            // Tạo hiệu ứng nổ
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);

            // Phát âm thanh nổ
            if (explosionSound != null)
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);

            Destroy(explosion, explosionDuration);
        }
    }
}
