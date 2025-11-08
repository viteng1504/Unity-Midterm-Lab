using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public float spawnInterval = 2f;
    public Transform player; // kéo Player vào Inspector

    void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroid), 1f, spawnInterval);
    }

    void SpawnAsteroid()
    {
        Camera cam = Camera.main;
        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;

        // Chọn ngẫu nhiên 1 cạnh: 0=trên, 1=dưới, 2=trái, 3=phải
        int side = Random.Range(0, 4);
        Vector3 spawnPos = Vector3.zero;

        switch (side)
        {
            case 0: // Trên
                spawnPos = new Vector3(
                    Random.Range(-camWidth / 2f, camWidth / 2f),
                    camHeight / 2f + 0.5f,
                    0
                );
                break;

            case 1: // Dưới
                spawnPos = new Vector3(
                    Random.Range(-camWidth / 2f, camWidth / 2f),
                    -camHeight / 2f - 0.5f,
                    0
                );
                break;

            case 2: // Trái
                spawnPos = new Vector3(
                    -camWidth / 2f - 0.5f,
                    Random.Range(-camHeight / 2f, camHeight / 2f),
                    0
                );
                break;

            case 3: // Phải
                spawnPos = new Vector3(
                    camWidth / 2f + 0.5f,
                    Random.Range(-camHeight / 2f, camHeight / 2f),
                    0
                );
                break;
        }

        // Tạo thiên thạch
        GameObject asteroid = Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);

        float randomScale = Random.Range(1f, 3f);
        asteroid.transform.localScale = new Vector3(randomScale, randomScale, 1f);

        Asteroid ast = asteroid.GetComponent<Asteroid>();
        if (ast != null)
        {
            Vector2 dirToPlayer = (player.position - spawnPos).normalized;
            ast.direction = dirToPlayer;

            asteroid.transform.localScale = new Vector3(randomScale, randomScale, 1f);

            ast.speed = Random.Range(1f, 2.5f) / randomScale;
        }
    }
}
