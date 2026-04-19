using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public GameObject obstacle;
    public float time = 3;
    bool canCreate = true;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CreateObstacle();
        cooldown();
    }

    float Rng()
    {
        float position = Random.Range(-3.5f, 3.5f);
        return position;
    }

    void CreateObstacle()
    {
        if(canCreate == true)
        {
            GameObject obstacle_instance = Instantiate(obstacle, new Vector3(3.5f, Rng(), 0), Quaternion.identity);
            Destroy(obstacle_instance, 10);
        }
    }

    void cooldown()
    {
        if (time > 0)
        {
            time -= Time.deltaTime;
            canCreate = false;
        }
        else
        {
            time = 3;
            canCreate = true;
        }
    }
}
