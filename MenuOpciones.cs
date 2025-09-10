using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuOpciones : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("Game_jump");
    }

    public void Leave()
    {
        Application.Quit();
    }
}