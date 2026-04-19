using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D player_rb;
    float jumpforce;
    
    void Start()
    {
        jumpforce = gameObject.GetComponent<EntityStats>().jumpforce;
        
        Debug.Log(jumpforce);
    }

    // Update is called once per frame
    void Update()
    {
        jump();
    }

    void jump()
    {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                player_rb.AddForce(Vector2.up * jumpforce, ForceMode2D.Impulse);
            }
    }
}
