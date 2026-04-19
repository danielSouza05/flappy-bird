using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public GameObject playerObject;
    bool isDead;
    public GameObject gameOverScrn;
    public int score;
    public Text Scorer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameOverScreen_function();
        actualscore();
        Scorer.text = score.ToString();
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("SampleScene");
    }

    void GameOverScreen_function()
    {
        isDead = playerObject.GetComponent<EntityStats>().isDead;

        if (isDead == true)
        {
            gameOverScrn.SetActive(true);
        }
    }

    int actualscore()
    {
        return score = playerObject.GetComponent<EntityStats>().score;
    }
}
