using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjetoAparecer : MonoBehaviour


{
    private void Start()
    {
        // Posicionar el objeto de forma aleatoria al inicio
        ReposicionarObjeto();
    }
    private void ReposicionarObjeto()
    {
        Vector3 randomPosition = new Vector3(Random.Range(-18f, 19f), 16f, Random.Range(-19f, 18f));
        transform.position = randomPosition;
        
    }
        
    private void OnDestroy()
    {
        
        ReposicionarObjeto(); // Reposicionar el objeto al ser destruido
    }
}



