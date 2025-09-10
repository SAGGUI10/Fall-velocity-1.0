using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectCollectible : MonoBehaviour

{   
    private void OnTriggerEnter(Collider other)
    {   
        if (other.tag == "Player")
        {
            ProgressBar progressBar = FindObjectOfType<ProgressBar>();
            if (progressBar != null)
            {
                progressBar.IncrementSlider(10);
            }
            Destroy(gameObject);
        }       
    }
}

