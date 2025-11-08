using System;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bullet;

    public float fireDelay = 0.25f;
    float fireCooldownTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        fireCooldownTimer -= Time.deltaTime; 
        if( Input.GetButton("Fire1") && fireCooldownTimer <=0 )
        {
            fireCooldownTimer = fireDelay;

            Instantiate(bullet, transform.position, transform.rotation);
        }
    }
}
