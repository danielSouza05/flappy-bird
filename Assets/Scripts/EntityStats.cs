using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityStats : MonoBehaviour
{
    public float jumpforce;
    public bool isDead;
    public int score;

    // Start is called before the first frame update
    void Start()
    {
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void death()
    {
        gameObject.GetComponent<PlayerMovement>().enabled = false;
        isDead = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Obstaculo"))
        {
            death();
        }

        if (collision.CompareTag("Score"))
        {
            score++;
        }
    }
}
