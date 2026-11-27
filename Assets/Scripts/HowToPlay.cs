using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class HowToPlay : MonoBehaviour
{
    public void OnMouseDown(int level)
    {
        SceneManager.LoadScene(level);
    }
 
}
