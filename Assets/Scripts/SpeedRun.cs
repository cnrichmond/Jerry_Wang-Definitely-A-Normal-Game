using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpeedRun : MonoBehaviour
{
    public void OnMouseDown(int level)
    {
        SceneManager.LoadScene(level);
    }
  
}
