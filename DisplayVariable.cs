using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DisplayVariable : MonoBehaviour

{
    // Referencia al objeto que contiene la variable
    public GameObject PuntajeGestor;
    // Referencia al componente de texto en el Canvas
    public TextMeshProUGUI textoEnCanvas;

    // Ejemplo de variable que queremos mostrar (puede ser pública o privada)
    private int puntaje;

    void Start()
    {
        // Supongamos que la variable está en un script llamado 'MiScript' en el objeto
        puntaje = PuntajeGestor.GetComponent<Puntaje>().puntaje;
    }

    void Update()
    {
        // Actualizar el texto del Canvas con el valor de la variable
        puntaje =PuntajeGestor.GetComponent<Puntaje>().puntaje;
        textoEnCanvas.text = "" + puntaje.ToString();
    }
}
