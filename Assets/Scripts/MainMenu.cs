using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public int levelReached = 4;
    public void OnMouseDown(int level)
    {
        SceneManager.LoadScene(level);
    }
   
    public void SaveLevelOnSkip()
    {
        PlayerPrefs.SetInt("levelReached", levelReached);
    }
}
