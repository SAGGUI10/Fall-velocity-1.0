using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Restar : MonoBehaviour
{
    
    public GameObject canvasPanel;
    


    public void RestartScene()
    {
        Time.timeScale = 1;
        if (canvasPanel != null)
        {
            canvasPanel.SetActive(false);
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    } 
    

}
