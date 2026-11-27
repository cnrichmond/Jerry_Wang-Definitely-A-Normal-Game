using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpeedRunTeleport : MonoBehaviour
{

    public int nextBuildIndexNumber;
    public SpeedrunTimer speedRun;
   
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CompleteLevel(nextBuildIndexNumber);
            SceneManager.LoadScene(nextBuildIndexNumber);

        }
    }
    public void CompleteLevel(int currentLevelBuildIndex)
    {
        if (speedRun != null)
        {
            if (!PlayerPrefs.HasKey("SpeedRunBestTime"))
            {
                PlayerPrefs.SetFloat("SpeedRunBestTime", speedRun.currentTime);
            }
            else if (speedRun.currentTime < PlayerPrefs.GetFloat("SpeedRunBestTime"))
            {
                PlayerPrefs.SetFloat("SpeedRunBestTime", speedRun.currentTime);
            }
        }
    }
}
