using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeltrasportanrCuandoY : MonoBehaviour
{
    
    public float coordenadaY = 10f;
    public Vector3 nuevaPosicion; 
    
    void Update()
    {
        if (transform.position.y <= coordenadaY)
        {
            teletrasportar();
        }
    }
    void teletrasportar()
    {
        transform.position = nuevaPosicion;
    }
}
