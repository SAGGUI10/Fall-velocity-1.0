using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverForFall : MonoBehaviour
{

    public Transform respwanPoint;
    public GameObject canvasPanel;
   
    
    private void OnTriggerEnter(Collider other)
    {
       PlayerTeleport player = other.GetComponent<PlayerTeleport>();
       if (player != null)
       {
        player.Teleport(respwanPoint.position);
        if (canvasPanel != null)
        {
            canvasPanel.SetActive(true);
            Time.timeScale = 0;
        }
       }
    }
    
}