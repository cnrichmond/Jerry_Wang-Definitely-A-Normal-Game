using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class Teleport : MonoBehaviour
{
   [SerializeField]private int currentBuildIndexNumber;
   [SerializeField]private int nextBuildIndexNumber;
  
    public void CompleteLevel(int currentLevelBuildIndex)
    {
        int levelReached = 0;
        //checking if level reached is stored
        if (PlayerPrefs.HasKey("levelReached"))
        {
            levelReached = PlayerPrefs.GetInt("levelReached", currentBuildIndexNumber);
        }

        if (currentLevelBuildIndex >= levelReached)
        {
            PlayerPrefs.SetInt("levelReached", currentLevelBuildIndex + 1);
            PlayerPrefs.Save();
        }
      
    }
   
    // Start is called before the first frame update
    void Start()
    {
        Text[] texts = FindObjectsByType<Text>(FindObjectsSortMode.None);
        for (int i = 0; i < texts.Length; i++) {
            Text text = texts[i];
            if (text)
            {
                if (false)
                {
                    text.font.characterInfo = null;
                }

                text.font.RequestCharactersInTexture(text.text, text.fontSize, text.fontStyle);
                text.FontTextureChanged();
            }
        }
        
        currentBuildIndexNumber = SceneManager.GetActiveScene().buildIndex;
        nextBuildIndexNumber = currentBuildIndexNumber + 1;
        PlayerPrefs.Save();
    }
    void Update()
    {
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CompleteLevel(nextBuildIndexNumber);
            SceneManager.LoadScene(nextBuildIndexNumber);

        }
    }

}

