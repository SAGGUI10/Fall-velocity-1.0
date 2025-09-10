using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderPoints : MonoBehaviour


{
    // Referencia al script que contiene la variable de puntaje
    public Puntaje puntajeScript;

    private void OnCollisionEnter(Collision collision)
    {
        // Verifica si el objeto con el que colisionamos es el que queremos destruir y contar para el puntaje.
        if (collision.collider.CompareTag("ColliderEspecifico"))
        {
            // Incrementa el puntaje en 10 usando el script externo.
            puntajeScript.puntaje += 10;

            // Destruye este objeto.
            Destroy(gameObject);

            // Actualiza el puntaje en algún lugar, por ejemplo, en la consola.
            Debug.Log("Puntaje: " + puntajeScript.puntaje);
        }
    }
}








