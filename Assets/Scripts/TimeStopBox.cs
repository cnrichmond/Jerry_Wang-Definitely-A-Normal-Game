using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeStopBox : MonoBehaviour
{
    public SpeedrunTimer speedrunTimer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            speedrunTimer.startTimer = false;
        }
    }


}


