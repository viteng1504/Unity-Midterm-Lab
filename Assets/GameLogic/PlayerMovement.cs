using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    float maxSpeed = 1f;
    float rotSpeed = 2f;
    float shipBoundaryRadius = 0.05f;

    public Sprite straightShip;
    public Sprite leftShip;
    public Sprite rightShip;

    public GameObject engineFlame;

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        engineFlame.SetActive(false);
    }

    void Update()
    {
        // Rotate ship 
        Quaternion rot  = transform.rotation;

        float z  = rot.eulerAngles.z;
        float horizontal = Input.GetAxis("Horizontal");
        z -= horizontal * rotSpeed ;
        rot = Quaternion.Euler(0, 0, z);   
        transform.rotation = rot;

        // Move the ship
        Vector3 pos  = transform.position;

        Vector3 velocity = new (0, Input.GetAxis("Vertical") * maxSpeed * Time.deltaTime, 0);
        pos += rot * velocity;

        transform.position = pos;


        //Lock camera boundary to avoid ship go outside
        float yLimit = Camera.main.orthographicSize;
        float xLimit = yLimit * Camera.main.aspect; // nửa chiều rộng
        float padding = shipBoundaryRadius;

        //lock on y
        if (pos.y > yLimit - padding)
            pos.y = yLimit - padding;
        else if (pos.y < -yLimit + padding)
            pos.y = -yLimit + padding;
        //lock on x
        if (pos.x > xLimit - padding)
            pos.x = xLimit - padding;
        else if (pos.x < -xLimit + padding)
            pos.x = -xLimit + padding;

        transform.position = pos;

        // change ship sprite
        if (horizontal < -0.1f)
            sr.sprite = leftShip;
        else if (horizontal > 0.1f)
            sr.sprite = rightShip;
        else
            sr.sprite = straightShip;

        //  ENGINE FLAME ANIMATION 
        float vertical = Input.GetAxis("Vertical");
        if (vertical > 0.1f)
            engineFlame.SetActive(true); // turn on flame
        else
            engineFlame.SetActive(false); // turn of flame
    }
}
