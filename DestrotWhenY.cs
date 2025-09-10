using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestrotWhenY : MonoBehaviour

{
    public float coordenadaYDestruccion = 16f;

    // Update is called once per frame
    void Update()
    {
        // Verificar si la coordenada Y del objeto alcanza el límite de destrucción
        if (transform.position.y <= coordenadaYDestruccion)
        {
            DestruirObjeto();
        }
    }

    void DestruirObjeto()
    {
        // Destruir el objeto actual
        Destroy(gameObject);
    }
}

