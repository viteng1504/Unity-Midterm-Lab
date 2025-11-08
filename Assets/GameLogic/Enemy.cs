using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public float stoppingDistance;
    public float retreatDistance;

    private float timeBtwShots;
    public float startTimeBtwShots;

    public GameObject enemyBullet;
    Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        
        GameObject foundPlayer = GameObject.FindWithTag("Player");
        if (foundPlayer != null)
            player = foundPlayer.transform;

        timeBtwShots = startTimeBtwShots;
    }

    // Update is called once per frame
    void Update()
    {
        if(player == null)
        {
            //find player's ship
            GameObject gameObject = GameObject.FindWithTag("Player");
            if (gameObject != null)
            {
                player = gameObject.transform;
            }
        }

        if(player == null)
        {
            return;
        }


        //rotate to face player
        Vector3 dir = player.position - transform.position;
        dir.Normalize();

        float zAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90;

        transform.rotation = Quaternion.Euler(0, 0, zAngle);

        // move to player and retreat
        if (Vector2.Distance(transform.position, player.position) > stoppingDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
        else if (Vector2.Distance(transform.position, player.position) < stoppingDistance &&
                 Vector2.Distance(transform.position, player.position) > retreatDistance)
        {
            transform.position = this.transform.position;
        }
        else if (Vector2.Distance(transform.position, player.position) < retreatDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, -speed * Time.deltaTime);
        }


        // shot bullet
        if (timeBtwShots <= 0 && Vector3.Distance(transform.position, player.position) < 1.5)
        {
            Instantiate(enemyBullet, transform.position, transform.rotation);
            timeBtwShots = startTimeBtwShots;
        }
        else
        {
            timeBtwShots -= Time.deltaTime;
        }

    }


}
