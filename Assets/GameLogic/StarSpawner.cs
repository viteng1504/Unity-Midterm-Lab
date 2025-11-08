using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject starPrefab;
    public float spawnInterval = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnStar), 1f, spawnInterval);
    }

    void SpawnStar()
    {
        // Tính giới hạn hiển thị dựa trên camera chính
        Camera cam = Camera.main;
        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;

        // Random vị trí trong vùng nhìn thấy
        float x = Random.Range(-camWidth / 2f, camWidth / 2f);
        float y = Random.Range(-camHeight / 2f, camHeight / 2f);

        Vector3 spawnPos = new Vector3(x, y, 0);
        Instantiate(starPrefab, spawnPos, Quaternion.identity);
    }
}
