using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIEventManager : MonoBehaviour
{
    public GameObject puntajeGestorPrefab;

    public void ResetScoreOnClick()
    {
        GameObject puntajeGestor = Instantiate(puntajeGestorPrefab);
        Puntaje puntajeScript = puntajeGestor.GetComponent<Puntaje>();
        if (puntajeScript != null)
        {
            puntajeScript.puntaje = 0;

        }
  
    }
}
