using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestarScoreButton : MonoBehaviour
{
    public Puntaje puntajeScript;
    
    public void ResetScore()
    {
        puntajeScript.puntaje = 0;
    }
}
