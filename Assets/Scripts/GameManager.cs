using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    public Movement Player;

    public static GameManager Instance;
    public GameObject gameOverPanel;


    void Start()
    {
        Time.timeScale = 1;
        if(gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            if (Instance != this)
            {
                Destroy(this.gameObject);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GameOver()
    {
        print("you died lol");
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
             Time.timeScale = 0;
        }
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
